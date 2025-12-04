using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace StealthGame
{
    public class Observer : MonoBehaviour
    {
        public Transform player1;
        public Transform player2;

        public GameObject GameOver;   // <-- ลาก UI GameOver มาใส่ใน Inspector

        bool m_IsPlayer1InRange;
        bool m_IsPlayer2InRange;

        void OnTriggerEnter(Collider other)
        {
            if (other.transform == player1)
            {
                m_IsPlayer1InRange = true;
            }
            else if (other.transform == player2)
            {
                m_IsPlayer2InRange = true;
            }
        }

        void OnTriggerExit(Collider other)
        {
            if (other.transform == player1)
            {
                m_IsPlayer1InRange = false;
            }
            else if (other.transform == player2)
            {
                m_IsPlayer2InRange = false;
            }
        }

        void Update()
        {
            if (m_IsPlayer1InRange)
            {
                CheckPlayer(player1);
            }

            if (m_IsPlayer2InRange)
            {
                CheckPlayer(player2);
            }
        }

        void CheckPlayer(Transform player)
        {
            Vector3 direction = player.position - transform.position + Vector3.up;
            Ray ray = new Ray(transform.position, direction);
            RaycastHit raycastHit;

            if (Physics.Raycast(ray, out raycastHit))
            {
                if (raycastHit.collider.transform == player)
                {
                    // เปิด UI GameOver
                    GameOver.SetActive(true);
                }
            }
        }
    }
}