using System;
using UnityEngine;

public static class CharacterAnimationState
{
    public enum Anim
    {
        Idle,
        Walk,
        AttackA,
        AttackB,
        Hit,
        Die,
        Run,
        Stunned,
        Meditate,
        Aim,
        Reload,
        Taunt,
        AttackC,
    }

    // Cached state hashes so Animator.Play doesn't allocate a string per call
    private static readonly int[] _hashes = BuildHashes();

    public static int Hash(Anim state) => _hashes[(int)state];

    private static int[] BuildHashes()
    {
        string[] names = Enum.GetNames(typeof(Anim));
        int[] hashes = new int[names.Length];
        for (int i = 0; i < names.Length; i++)
            hashes[(int)Enum.Parse(typeof(Anim), names[i])] = Animator.StringToHash(names[i]);
        return hashes;
    }
}
