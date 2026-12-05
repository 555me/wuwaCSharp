using System;

public class NormalLoadingViewGlobalData : IStaticVariableResetter
{
	private static CustomPromise? FirstProgressPromiseInternal;

	private static CustomPromise? FinishPromiseInternal;

	private static bool IsNotifyCloseViewInternal;

	public static CustomPromise? FirstProgressPromise => FirstProgressPromiseInternal;

	public static CustomPromise? FinishPromise => FinishPromiseInternal;

	public static bool IsNotifyCloseView => IsNotifyCloseViewInternal;

	static NormalLoadingViewGlobalData()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateFirstProgressPromise()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
		FirstProgressPromiseInternal = new CustomPromise();
	}

	public static void FinishFirstProgressPromise()
	{
		FirstProgressPromiseInternal.SetResult();
		FirstProgressPromiseInternal = null;
	}

	public static void CreateFinishPromisePromise()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
		FinishPromiseInternal = new CustomPromise();
	}

	public static void FinishEndPromise()
	{
		CustomPromise? finishPromiseInternal = FinishPromiseInternal;
		if (finishPromiseInternal != null)
		{
			finishPromiseInternal.SetResult();
		}
		FinishPromiseInternal = null;
	}

	public static void ResetNotifyCloseView()
	{
		IsNotifyCloseViewInternal = false;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		FirstProgressPromiseInternal = null;
		FinishPromiseInternal = null;
		IsNotifyCloseViewInternal = false;
	}
}
