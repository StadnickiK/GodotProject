using Godot;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.ConstrainedExecution;

public partial class Node3DPoolLoader : Node3D
{
    [Export]
    string Path { get; set; } = "res://Projectiles/";

    [Export]
    bool Log { get; set; } = false;

    [Export]
    string Node3DPoolPath = ScenePaths.Instance.Node3DPoolPath;

    PackedScene packedScene;

    private static readonly HashSet<string> validExtensions = new HashSet<string>()
    {
        "tscn",
        "TSCN"
        // Other possible extensions
    };

    GameLogger gameLogger = GameLogger.Instance;

    public Dictionary<string, Node3DPool> Node3DPools { get; set; } = new();

    void LogMessage(string message)
    {
        if (Log) gameLogger.LogInfo(message);
    }

    public override void _Ready()
    {
        packedScene = ResourceLoader.Load<PackedScene>(Node3DPoolPath);
        LoadDirContents(Path);
    }

    void LoadFile(string path, string name)
    {
        var pool = packedScene.Instantiate<Node3DPool>();
        pool.Node3DPath = path;
        if(!Node3DPools.ContainsKey(name.GetBaseName()))
            Node3DPools.Add(name.GetBaseName(), pool);
        else
            if(Log)
                LogMessage("[Warning] Node3DPoolLoader " + Name + " already contains key " + name.GetBaseName() + " from " + path);
        AddChild(pool);
    }

    void LoadDirContents(string path)
    {
        using var dir = DirAccess.Open(path);
        if (dir != null)
        {
            dir.ListDirBegin();
            string fileName = dir.GetNext();
            while (fileName != "")
            {
                if (validExtensions.Contains(fileName.GetExtension()))
                    LoadFile(path + "/" + fileName, fileName);
                fileName = dir.GetNext();
            }
        }
        else
        {
            GD.Print("An error occurred when trying to access the path " + path);
        }
    }

    public T Rent<T>(string poolName)
    {
        return Node3DPools[poolName].GetNode<T>();
    }
}
