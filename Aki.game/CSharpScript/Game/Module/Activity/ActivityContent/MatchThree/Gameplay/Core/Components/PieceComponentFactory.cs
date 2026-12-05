using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;

public static class PieceComponentFactory
{
	public static IPieceComponent? Create(int componentId)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		Nullable componentConfig = MatchThreeConfig.Instance.GetComponentConfig(componentId);
		if (!componentConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)346, (ELogAuthor)88, "组件配置缺失", new ReadOnlySpan<(string, object)>(("Id", (object)componentId)));
			return null;
		}
		MatchThreeComponent value = componentConfig.Value;
		EPieceComponentType type = (EPieceComponentType)value.Type;
		switch (type)
		{
		case EPieceComponentType.Fallable:
			return new FallableComponent();
		case EPieceComponentType.Swappable:
			return new SwappableComponent();
		case EPieceComponentType.Block:
			return new BlockComponent();
		case EPieceComponentType.LandRemove:
			return new LandRemoveComponent();
		case EPieceComponentType.Ultimate:
			return new UltimateComponent();
		case EPieceComponentType.CrossClear:
			return new CrossClearComponent();
		case EPieceComponentType.Clearable:
			return new ClearableComponent();
		case EPieceComponentType.Matchable:
			return new MatchableComponent();
		case EPieceComponentType.AdjacentBreak:
			return new AdjacentBreakComponent();
		case EPieceComponentType.Health:
			value = componentConfig.Value;
			return new HealthComponent(value.Params(0));
		case EPieceComponentType.ChargeGain:
			value = componentConfig.Value;
			return new ChargeGainComponent(value.Params(0));
		case EPieceComponentType.TurnGain:
			value = componentConfig.Value;
			return new TurnGainComponent(value.Params(0));
		case EPieceComponentType.Bomb:
		{
			value = componentConfig.Value;
			int rows = value.Params(0);
			value = componentConfig.Value;
			return new BombComponent(rows, value.Params(1));
		}
		case EPieceComponentType.Chain:
			value = componentConfig.Value;
			return new ChainComponent(value.Params(0));
		default:
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("type", (int)type);
			buffer[1] = ("Id", componentId);
			instance.Error((ELogModule)346, (ELogAuthor)88, "未知组件类型", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		}
	}

	public static EPieceComponentType GetComponentType(IPieceComponent comp)
	{
		if (comp is FallableComponent)
		{
			return EPieceComponentType.Fallable;
		}
		if (comp is SwappableComponent)
		{
			return EPieceComponentType.Swappable;
		}
		if (comp is BlockComponent)
		{
			return EPieceComponentType.Block;
		}
		if (comp is LandRemoveComponent)
		{
			return EPieceComponentType.LandRemove;
		}
		if (comp is UltimateComponent)
		{
			return EPieceComponentType.Ultimate;
		}
		if (comp is CrossClearComponent)
		{
			return EPieceComponentType.CrossClear;
		}
		if (comp is ClearableComponent)
		{
			return EPieceComponentType.Clearable;
		}
		if (comp is MatchableComponent)
		{
			return EPieceComponentType.Matchable;
		}
		if (comp is AdjacentBreakComponent)
		{
			return EPieceComponentType.AdjacentBreak;
		}
		if (comp is HealthComponent)
		{
			return EPieceComponentType.Health;
		}
		if (comp is ChargeGainComponent)
		{
			return EPieceComponentType.ChargeGain;
		}
		if (comp is TurnGainComponent)
		{
			return EPieceComponentType.TurnGain;
		}
		if (comp is BombComponent)
		{
			return EPieceComponentType.Bomb;
		}
		if (comp is ChainComponent)
		{
			return EPieceComponentType.Chain;
		}
		return (EPieceComponentType)0;
	}
}
