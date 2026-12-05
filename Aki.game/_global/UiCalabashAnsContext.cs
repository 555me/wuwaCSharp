using System.Runtime.CompilerServices;
using UnrealEngine;

public class UiCalabashAnsContext : UiAnsContextBase
{
	public FName Socket
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public bool IsRotate { get; }

	public UiCalabashAnsContext(FName socket, bool isRotate)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Socket = socket;
		IsRotate = isRotate;
	}

	public override bool IsEqual(UiAnsContextBase inAnsContext)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (inAnsContext is UiCalabashAnsContext uiCalabashAnsContext)
		{
			return Socket == uiCalabashAnsContext.Socket;
		}
		return false;
	}
}
