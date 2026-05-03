using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Bot : MonoBehaviour
{
    NavMeshAgent agent;
    public GameObject target; // El policía

    // Máquina de estados para el trabajo
    enum State { Idle, Pursue, Evade, Wander, Hide, Complex }
    State currentState = State.Idle;

    // Variables para Wander[cite: 1]
    Vector3 wanderTarget = Vector3.zero;
    public float wanderRadius = 10f;
    public float wanderDistance = 15f;
    public float wanderJitter = 2f;

    void Start()
    {
        agent = this.GetComponent<NavMeshAgent>(); 
    }

    // --- MÉTODOS BASE ---

    void Seek(Vector3 location)
    {
        agent.SetDestination(location); 
    }

    void Flee(Vector3 location)
    {
        Vector3 fleeVector = location - transform.position;
        agent.SetDestination(transform.position - fleeVector); 
    }

    // --- COMPORTAMIENTOS EXIGIDOS[cite: 1] ---

    void Pursue()
    {
        Vector3 targetDir = target.transform.position - transform.position;
        float relativeSpeed = agent.speed + target.GetComponent<NavMeshAgent>().velocity.magnitude;
        float lookAhead = targetDir.magnitude / relativeSpeed;
        Seek(target.transform.position + target.transform.forward * lookAhead);
    }

    void Evade()
    {
        Vector3 targetDir = target.transform.position - transform.position;
        float lookAhead = targetDir.magnitude / (agent.speed + target.GetComponent<NavMeshAgent>().velocity.magnitude);
        Flee(target.transform.position + target.transform.forward * lookAhead);
    }

    void Wander()
    {
        wanderTarget += new Vector3(Random.Range(-1f, 1f) * wanderJitter, 0, Random.Range(-1f, 1f) * wanderJitter);
        wanderTarget.Normalize();
        wanderTarget *= wanderRadius;

        Vector3 targetLocal = wanderTarget + new Vector3(0, 0, wanderDistance);
        Vector3 targetWorld = this.gameObject.transform.TransformPoint(targetLocal);
        Seek(targetWorld);
    }

    void Hide()
    {
        float dist = Mathf.Infinity;
        Vector3 chosenSpot = Vector3.zero;

        // SOLUCIÓN SI World.Instance NO FUNCIONA: 
        // Buscamos los objetos que tengan el Tag "Obstacle" (asegúrate de ponerles el Tag en Unity)
        GameObject[] obstacles = GameObject.FindGameObjectsWithTag("hide");

        foreach (GameObject o in obstacles)
        {
            Vector3 hideDir = o.transform.position - target.transform.position;
            Vector3 hidePos = o.transform.position + hideDir.normalized * 5f;

            if (Vector3.Distance(transform.position, hidePos) < dist)
            {
                chosenSpot = hidePos;
                dist = Vector3.Distance(transform.position, hidePos);
            }
        }

        if (dist < Mathf.Infinity) Seek(chosenSpot);
    }

    // --- PERCEPCIÓN PARA EL COMPORTAMIENTO COMPLEX[cite: 1] ---

    bool TargetCanSeeMe()
    {
        Vector3 toAgent = transform.position - target.transform.position;
        float angle = Vector3.Angle(target.transform.forward, toAgent);
        // Si el ángulo es menor a 60, el policía nos está mirando[cite: 2]
        return angle < 60f;
    }

    bool IsTargetInRange()
    {
        return Vector3.Distance(transform.position, target.transform.position) < 15f;
    }

    void Update()
    {
        // Inputs para cambiar de comportamiento[cite: 1]
        if (Input.GetKeyDown(KeyCode.P)) currentState = State.Pursue;
        if (Input.GetKeyDown(KeyCode.E)) currentState = State.Evade;
        if (Input.GetKeyDown(KeyCode.R)) currentState = State.Wander;
        if (Input.GetKeyDown(KeyCode.H)) currentState = State.Hide;
        if (Input.GetKeyDown(KeyCode.C)) currentState = State.Complex;

        // Máquina de estados[cite: 1]
        switch (currentState)
        {
            case State.Pursue: Pursue(); break;
            case State.Evade: Evade(); break;
            case State.Wander: Wander(); break;
            case State.Hide: Hide(); break;
            case State.Complex:
                if (TargetCanSeeMe()) Hide();
                else if (IsTargetInRange()) Pursue();
                else Wander();
                break;
        }
    }
}