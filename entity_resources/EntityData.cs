using GameStateData;
using Godot;
using System;
[GlobalClass]
public partial class EntityData : Resource
{
    [Export]
    public float maxHealth = 10.0f;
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
   
    private StringName _animLibraryPath; // field

    public StringName animLibraryName   // NOTE!!! The getter here is getting the filename of the SAVED animation library, the name of the file must match the name of the animation library
    {
        get { return entityAnimLibrary.ResourcePath.Split('/')[entityAnimLibrary.ResourcePath.Split('/').Length - 1].Replace(".res", ""); }   // get method
        set { _animLibraryPath = value; }  // set method
    }
    [Export]
    public float scaleMod = 1.0f;
    [Export]
    public float scaleVariance = 0.1f;
    [Export]
    public float outlineValue = 0.1f;
    [Export]
    public int numShields = 0;
    [Export]
    public PackedScene[] combatActionScenes;

}
