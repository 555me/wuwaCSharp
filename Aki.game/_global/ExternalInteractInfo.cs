using System;
using System.Runtime.CompilerServices;
using Aki.TDConfigMgr.Action;

public class ExternalInteractInfo
{
	public string Text { get; set; }

	public EInteractIcon IconType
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

	public Action Callback { get; set; }
}
