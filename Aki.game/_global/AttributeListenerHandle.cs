using System;
using System.Runtime.CompilerServices;
using Aki.Protocol;

public readonly struct AttributeListenerHandle
{
	public EAttributeType Id
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public Action<EAttributeType, float, float> Callback { get; }

	public AttributeListenerHandle(EAttributeType id, Action<EAttributeType, float, float> callback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Id = id;
		Callback = callback;
	}
}
