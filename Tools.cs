using Godot;
using System;
using System.Collections.Generic;


    public static class Tools
	{
	public static Vector3 GetMouseWorldPosition(Node3D node, Camera3D camera, PhysicsRayQueryParameters3D _querry, float ray_length = 1000f)
    {
        var mousePos = node.GetViewport().GetMousePosition();
        var from = camera.ProjectRayOrigin(mousePos);
        var to = from + camera.ProjectRayNormal(mousePos) * ray_length;
        _querry.From = from;
        _querry.To = to;
        Vector3 p = Vector3.Zero;
        var space_state = node.GetWorld3D().DirectSpaceState;
        var state = space_state.IntersectRay(_querry);
        if (state.ContainsKey("position"))
        {
            p = (Vector3)state["position"];
        }
        return p;
    }

    public static bool IsTargetWithinGuidance(Vector2 HorizontalGuidance, Vector2 VerticalGuidance, Node3D turret, Vector3 targetPosition)
    {
        // Direction from turret to target in world space
        Vector3 direction = targetPosition - turret.GlobalPosition;

        // if (direction.LengthSquared() < 0.0001f)
        //     return true;

        direction = direction.Normalized();

        // Convert the direction into turret-local space
        Vector3 localDirection = turret.GlobalTransform.Basis.Inverse() * direction;

        // Godot's forward direction is -Z
        float horizontalAngle = Mathf.RadToDeg(
            Mathf.Atan2(localDirection.X, -localDirection.Z)
        );

        float verticalAngle = Mathf.RadToDeg(
            Mathf.Atan2(
                localDirection.Y,
                Mathf.Sqrt(
                    localDirection.X * localDirection.X +
                    localDirection.Z * localDirection.Z
                )
            )
        );

        return horizontalAngle <= HorizontalGuidance.X &&
            horizontalAngle >= HorizontalGuidance.Y &&
            verticalAngle <= VerticalGuidance.X &&
            verticalAngle >= VerticalGuidance.Y;
    }

    public static void UpdatePosition(Node3D Node3D, Vector3 position)
    {
        var transform = Node3D.Transform;
        transform.Origin = position;
        Node3D.Transform = transform;
    }

    public static void ReparentNodeDeffered(Node node, Node newParent)
    {
        var parent = node.GetParent();
        if(parent != null) 
            node.CallDeferred(Node.MethodName.Reparent, newParent);
        else 
            newParent.CallDeferred(Node.MethodName.AddChild, node);
    }

    public static void ReparentNode(Node node, Node newParent)
    {
    node.GetParent()?.RemoveChild(node);
    if(node.GetParent() == null) newParent.AddChild(node);
    }
    

    public static Vector2 CalculateSpread(Vector3 from, Vector3 to, Vector2 spread, float range)
    {
        return from.DistanceTo(to)/range * spread;
    }

		// public static Dictionary<T, Y> GodotDictionaryToSystemDictionary<T,Y>( Godot.Collections.Dictionary<T, Y> sourceDictionary){
		// 	var result = new Dictionary<T,Y>();
		// 	foreach(var item in sourceDictionary){
		// 		result.Add(item.Key, item.Value);
		// 	}
		// 	return result;
		// }

		// public static List<T> GodotArrayToSystemList<T>( Godot.Collections.Array<T> sourceList){
		// 	var result = new List<T>();
		// 	foreach(var item in sourceList){
		// 		result.Add(item);
		// 	}
		// 	return result;
		// }    

		// 	public static Dictionary<T, List<int>> GodotDictionaryWithListToSystemDictionary<T>( Godot.Collections.Dictionary<T, Godot.Collections.Array<int>> sourceDictionary){
		// 	var result = new Dictionary<T,List<int>>();
		// 	foreach(var item in sourceDictionary){
		// 		var list = GodotArrayToSystemList<int>(sourceDictionary[item.Key]);
		// 		result.Add(item.Key, list);
		// 	}
		// 	return result;
		// }
	}




