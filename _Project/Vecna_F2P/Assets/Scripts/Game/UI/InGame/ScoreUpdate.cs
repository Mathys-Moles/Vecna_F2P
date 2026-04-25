using UnityEngine;
using UnityEngine.UI;

public class ScoreUpdate : MonoBehaviour
{
    [SerializeField] private Image[] _Left;
    [SerializeField] private Image[] _Right;
    [SerializeField] private Image _Middle;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager.onTeamWin += UpdateScore;
    }

    private void UpdateScore(bool pTeam)
    {
        bool lChange = false;
        if (pTeam)
        {
            for (int i = 0; i < _Left.Length; i++)
            {
                if (_Left[i].color != Color.blue) { _Left[i].color = Color.blue; lChange = true; break; }
            }
        }
        else
        {
            for (int i = 0; i < _Right.Length; i++)
            {
                if (_Right[i].color != Color.red) { _Right[i].color = Color.red; lChange = true; break; }
            }
        }
        if (!lChange)
        {
            if(pTeam) _Middle.color = Color.blue;
            else _Middle.color = Color.red;
        }
    }


}
