using UnityEngine;

[CreateAssetMenu(fileName = "MathLevelConfig", menuName = "Configs/MathLevelConfig")]
public class MathLevelConfig : ScriptableObject
{
    [Header("Settings")] 
    public int MaxNumber;
    public int MinNumber;
    public int TotalNumberOfQuestions;
}
