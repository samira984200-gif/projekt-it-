using System.Collections.Generic;   // Giver adgang til List<T>
using UnityEngine;

public class SkeletonManager : MonoBehaviour
{
    [Header("Bones configured in the Inspector")]
    public List<Bone> bones;         // Her lægger du alle knoglerne ind manuelt
}