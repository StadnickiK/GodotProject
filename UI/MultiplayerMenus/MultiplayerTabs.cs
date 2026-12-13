using Godot;
using System;

public partial class MultiplayerTabs : TabContainer
{
    public UI_List BattleList { get; set; }

    public UI_List CampaignList { get; set; }

    public CustomLANBattle CustomLANBattle { get; set; }
    public override void _Ready()
    {
        base._Ready();
        BattleList = GetNode<UI_List>("BattleList");
        CampaignList = GetNode<UI_List>("CampaignList");
        CustomLANBattle = GetNode<CustomLANBattle>("CustomLANBattle");
    }

    

}
