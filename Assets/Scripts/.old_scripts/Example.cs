using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Example : MonoBehaviour
{
    public int maxIterations = 0;
    public int MaxIterations { get { return m_maxIterations; } set { m_maxIterations = value; } }
    int m_maxIterations = 0;

    public void DoSomething(int iterations)
    {
        for (int i = 0; i < maxIterations; i++)
        {
            if (iterations < m_maxIterations)
            {

            }
        }
    }
    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
