using System.Runtime.CompilerServices;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Monster;

public class PinballMonsterRiskTypeTitleGridData : IMultiTemplateGridData<PinballMonsterRiskType, PinballMonsterRiskTypeTitleItem>, IMultiTemplateGridData
{
	public PinballMonsterRiskType Data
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

	object IMultiTemplateGridData.Data
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return Data;
		}
	}

	public PinballMonsterRiskTypeTitleGridData(PinballMonsterRiskType data)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
	}

	public int GetTemplateIndex()
	{
		return 0;
	}

	public PinballMonsterRiskTypeTitleItem CreateProxy()
	{
		return new PinballMonsterRiskTypeTitleItem();
	}

	ISyncGridProxy IMultiTemplateGridData.CreateProxy()
	{
		return CreateProxy();
	}
}
