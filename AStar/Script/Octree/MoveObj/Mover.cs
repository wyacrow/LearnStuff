using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Octrees;
using UnityEditor;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class Mover : MonoBehaviour
{
    public bool drawPath = false;
    public float moveSpeed = 2f;
    public float arrivalDistance = .5f;
    public float turningSpeed = 2f;

    int currentWayPointIdx;
    OctreeNode currentNode;
    Vector3 destination;

    public OctreeGenerator octreeGenerator;
    Graph graph;

    void Start()
    {
        graph = octreeGenerator.waypoints;
        currentNode = GetClosestNode(transform.position);
        GetRandomDestination();
    }

    void Update()
    {
        if (graph == null) return;

        if (graph.GetPathLength() == 0 || currentWayPointIdx >= graph.GetPathLength())
        {
            currentNode = GetClosestNode(transform.position);
            GetRandomDestination();
            return;
        }

        if (Vector3.Distance(graph.GetPathNode(currentWayPointIdx).bounds.center, transform.position) < arrivalDistance)
        {
            currentWayPointIdx++;
            Debug.Log($"Reach waypoint {currentWayPointIdx}");
        }

        if (currentWayPointIdx < graph.GetPathLength())
            MoveToTargetNode();
        else
        {
            currentNode = GetClosestNode(transform.position);
            GetRandomDestination();
        }
    }

    void MoveToTargetNode()
    {
        currentNode = graph.GetPathNode(currentWayPointIdx);
        destination = currentNode.bounds.center;
        Vector3 targetDir = destination - transform.position;
        targetDir.Normalize();
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(targetDir), turningSpeed * Time.deltaTime);
        //transform.position = Vector3.Lerp(transform.position, destination, Time.deltaTime * moveSpeed);
        transform.Translate(0, 0, moveSpeed * Time.deltaTime);
    }

    OctreeNode GetClosestNode(Vector3 currentPos)
    {
        OctreeNode closestNode = null;
        float closestDistance = Mathf.Infinity;

        foreach (var pair in graph.nodes)
        {
            OctreeNode node = pair.Key;
            float distance = (currentPos - node.bounds.center).sqrMagnitude;
            if (distance < closestDistance)
            {
                closestNode = node;
                closestDistance = distance;
            }
        }

        return closestNode;
    }

    void GetRandomDestination()
    {
        OctreeNode destinationNode;
        do
        {
            destinationNode = graph.nodes.ElementAt(Random.Range(0, graph.nodes.Count)).Key;

        } while (!graph.AStar(currentNode, destinationNode));
        currentWayPointIdx = 0;
    }

    void OnDrawGizmos()
    {
        if (drawPath == false) return;
        if (graph == null || graph.GetPathLength() == 0) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(graph.GetPathNode(0).bounds.center, 0.5f);//起始点

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(graph.GetPathNode(graph.GetPathLength() - 1).bounds.center, 0.5f);//结束点

        Gizmos.color = Color.green;
        for (int i = 0; i < graph.GetPathLength(); i++)
        {
            Gizmos.DrawWireSphere(graph.GetPathNode(i).bounds.center, 0.3f);
            if (i < graph.GetPathLength() - 1)
            {
                Vector3 start = graph.GetPathNode(i).bounds.center;
                Vector3 end = graph.GetPathNode(i + 1).bounds.center;
                Gizmos.DrawLine(start, end);
            }
        }
    }
}
