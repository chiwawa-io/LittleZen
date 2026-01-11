using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Configs/MatchLevel")]
public class MatchGameConfig : ScriptableObject
{
    public int Rows;
    public int Columns; 
    public List<Sprite> CardIcons; 
    public Sprite CardBackImage;
}
