using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic.Skills;

public sealed class ChainSkill(MatchThreeSkill cfg) : ISkill
{
	private readonly int[] Params = cfg.GetParamsArray();

	private readonly bool IsUltimate = cfg.Type == 4;

	private readonly int[] ChainExtra = ((cfg.Type != 4) ? new int[1] { 15 } : new int[1] { 16 });

	public int Id { get; } = cfg.Id;

	public int EnergyNode { get; } = cfg.Energy;

	public string? Icon { get; } = cfg.Icon;

	public string? Name { get; } = cfg.Name;

	public ESkillCastEffect CastEffect => ESkillCastEffect.Chain;

	public void Release(ISkillContext ctx)
	{
		if (Params.Length < 1)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Id", Id);
			buffer[1] = ("ParamCount", Params.Length);
			instance.Error((ELogModule)346, (ELogAuthor)88, "[ChainSkill] 技能参数缺失（需 [个数]）", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			IReadOnlyList<GridPosition> readOnlyList = ctx.PickChainCells(Params[0], out var anyEffectCarrier);
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				ctx.AttachChain(readOnlyList[i], ChainExtra, !anyEffectCarrier && i == 0, !IsUltimate);
			}
		}
	}
}
