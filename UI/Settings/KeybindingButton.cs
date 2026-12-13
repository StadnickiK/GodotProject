using System;
using System.Collections.Generic;
using Godot;

/// <summary>A reusable button that displays and rebinds one key in an InputMap action.</summary>
[GlobalClass]
public partial class KeybindingButton : Button
{
    [Export] public string ActionName { get; set; } = "";
    [Export] public int BindingIndex { get; set; }

    private bool _waitingForKey;

    public event Action? BindingChanged;

    public override void _Ready()
    {
        FocusMode = FocusModeEnum.All;
        Pressed += BeginRebind;
        RefreshLabel();
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (!_waitingForKey || @event is not InputEventKey keyEvent || !keyEvent.Pressed || keyEvent.Echo)
            return;

        AcceptEvent();
        if (keyEvent.PhysicalKeycode == Key.Escape)
        {
            _waitingForKey = false;
            RefreshLabel();
            return;
        }

        Key pressedKey = keyEvent.PhysicalKeycode != Key.None
            ? keyEvent.PhysicalKeycode
            : keyEvent.Keycode;
        if (pressedKey == Key.None)
            return;

        SetBinding(pressedKey);
        _waitingForKey = false;
        RefreshLabel();
        BindingChanged?.Invoke();
    }

    private void BeginRebind()
    {
        _waitingForKey = true;
        Text = "Press a key… (Esc to cancel)";
        GrabFocus();
    }

    private void SetBinding(Key key)
    {
        var action = new StringName(ActionName);
        if (!InputMap.HasAction(action))
            InputMap.AddAction(action);

        var actionEvents = InputMap.ActionGetEvents(action);
        var keyBindings = new List<InputEventKey>();
        var oldKeyBindings = new List<InputEventKey>();
        foreach (InputEvent inputEvent in actionEvents)
        {
            if (inputEvent is InputEventKey keyEvent && keyEvent.PhysicalKeycode != Key.None)
            {
                keyBindings.Add(keyEvent);
                oldKeyBindings.Add(keyEvent);
            }
        }

        if (BindingIndex < 0 || BindingIndex >= keyBindings.Count)
            return;

        keyBindings[BindingIndex] = new InputEventKey { PhysicalKeycode = key };
        foreach (InputEventKey oldBinding in oldKeyBindings)
            InputMap.ActionEraseEvent(action, oldBinding);

        foreach (InputEventKey keyBinding in keyBindings)
            InputMap.ActionAddEvent(action, keyBinding);
    }

    public void RefreshLabel()
    {
        if (string.IsNullOrWhiteSpace(ActionName))
        {
            Text = "Unassigned";
            return;
        }

        var action = new StringName(ActionName);
        if (!InputMap.HasAction(action))
        {
            Text = "Unbound";
            return;
        }

        int currentBindingIndex = 0;
        foreach (InputEvent inputEvent in InputMap.ActionGetEvents(action))
        {
            if (inputEvent is not InputEventKey keyEvent || keyEvent.PhysicalKeycode == Key.None)
                continue;

            if (currentBindingIndex++ == BindingIndex)
            {
                Text = OS.GetKeycodeString(keyEvent.PhysicalKeycode);
                return;
            }
        }

        Text = "Unbound";
    }

    public void CancelRebind()
    {
        _waitingForKey = false;
        RefreshLabel();
    }

    public void ResetToDefault(Key key)
    {
        _waitingForKey = false;
        SetBinding(key);
        RefreshLabel();
        BindingChanged?.Invoke();
    }
}
