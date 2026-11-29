using System;
using System.Runtime.CompilerServices;
using Aki.Protocol;

namespace CSharpScript.Game.Module.QuestNew.Controller;

public class QuestStateUpdateData
{
	public int QuestId { get; set; }

	public QuestState State
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public EQuestStatusUpdateReason UpdateReason { get; set; }

	public Action? OnAfterUpdate { get; set; }
}
