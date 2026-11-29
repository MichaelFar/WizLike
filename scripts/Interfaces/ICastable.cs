using Godot;
using System;
using System.Collections.Generic;

public interface ICastable
{
    public bool CanCast();
    public void CastSpell(TargetArea[] targets);
}
