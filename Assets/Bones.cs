using UnityEngine;

[System.Serializable]               // Gør at felterne ses i Inspector
public class Bone
{
    public string boneName;         // Visningsnavn i UI/Console
    public GameObject boneObject;   // Selve knogle-objektet i scenen
    public string description;      // Kort faglig beskrivelse
}