using GameStateData;
using Godot;
using System;
[GlobalClass]
public partial class EntityData : Resource
{
    [Export]
    public float maxHealth = 10.0f;
    public float currentHealth = 0.0f;
    [Export]
    public SpellElements element;
    [Export]
    public Texture2D entitySprite;
    [Export]
    public ShaderMaterial outlineShader;
    [Export]
    public int HFrames = 1;
    [Export]
    public int VFrames = 1;
    [Export]
    public AnimationLibrary entityAnimLibrary;
    [Export]
    public float scaleMod = 1.0f;
    [Export]
    public float outlineValue = 0.1f;

}
