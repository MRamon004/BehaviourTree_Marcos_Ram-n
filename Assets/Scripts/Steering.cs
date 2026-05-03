using UnityEngine;
using UnityEngine.AI;

public static class Steering
{
    public static Vector3 Pursue(NavMeshAgent agent, NavMeshAgent target)
    {
        Vector3 targetDir = target.transform.position - agent.transform.position;
        float relativeHeading = Vector3.Dot(agent.transform.forward, target.transform.forward);

        // Si el objetivo está de frente, vamos directo a él
        if (Vector3.Dot(targetDir, agent.transform.forward) > 0 && relativeHeading < -0.95f)
        {
            return target.transform.position;
        }

        // Predicción: tiempo = distancia / (velocidad_agente + velocidad_objetivo)
        float lookAheadTime = targetDir.magnitude / (agent.speed + target.velocity.magnitude);

        // El punto de destino es la posición actual del target + su velocidad por el tiempo estimado
        return target.transform.position + target.velocity * lookAheadTime;
    }

    // TASK: EVADE (Huir con predicción)
    public static Vector3 Evade(NavMeshAgent agent, NavMeshAgent target)
    {
        Vector3 targetDir = target.transform.position - agent.transform.position;

        // Fórmula de predicción igual que Pursue
        float lookAheadTime = targetDir.magnitude / (agent.speed + target.velocity.magnitude);

        // Calculamos dónde estará el policía y nos alejamos de ese punto[cite: 1]
        Vector3 futurePosition = target.transform.position + target.velocity * lookAheadTime;
        return agent.transform.position + (agent.transform.position - futurePosition);
    }

    // TASK: WANDER (Merodear usando un círculo)[cite: 1]
    public static Vector3 Wander(NavMeshAgent agent, float distance, float radius, ref float jitterAngle)
    {
        // 1. Añadimos un pequeño cambio aleatorio al ángulo actual (jitter)[cite: 1]
        jitterAngle += Random.Range(-1f, 1f) * 30f; // 30 es un valor de ejemplo para variabilidad[cite: 1]

        // 2. Calculamos la posición en el círculo basándonos en el ángulo[cite: 1]
        Vector3 circleCenter = agent.transform.position + agent.transform.forward * distance;
        Vector3 offset = new Vector3(Mathf.Cos(jitterAngle), 0, Mathf.Sin(jitterAngle)) * radius;

        return circleCenter + offset;
    }

    // TASK: HIDE (Esconderse detrás de objetos)[cite: 1]
    public static Vector3 Hide(NavMeshAgent agent, NavMeshAgent target, GameObject[] obstacles)
    {
        float distToClosest = float.MaxValue;
        Vector3 bestHideSpot = agent.transform.position;

        foreach (GameObject obj in obstacles)
        {
            // Calculamos la dirección desde el policía al obstáculo[cite: 1]
            Vector3 hideDir = obj.transform.position - target.transform.position;

            // El punto de escondite está detrás del objeto (sumamos una distancia de margen)[cite: 1]
            Vector3 hideSpot = obj.transform.position + hideDir.normalized * 2.0f;

            // Nos quedamos con el punto de escondite más cercano al ladrón[cite: 1]
            if (Vector3.Distance(agent.transform.position, hideSpot) < distToClosest)
            {
                distToClosest = Vector3.Distance(agent.transform.position, hideSpot);
                bestHideSpot = hideSpot;
            }
        }
        return bestHideSpot;
    }
}