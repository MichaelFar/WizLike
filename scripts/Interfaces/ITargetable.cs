using Godot;
using System;

public interface ITargetable
{
    public uint GetTargetMask();
    public bool CanTarget();
    public void ExecuteCardEffect();
}
