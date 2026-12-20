using System;

[Model(0)]
public class MechaPerformModel : ModelBase
{
	private const int ChangeDriverRequestTimeout = 2000;

	private long ChangeDriverRequestTime;

	private int ChangeDriverRequestSeq;

	private static MechaPerformModel? _Instance;

	public bool ChangeDriverRequesting
	{
		get
		{
			if (ChangeDriverRequestTime <= 0)
			{
				return false;
			}
			if (DateTimeOffset.Now.ToUnixTimeMilliseconds() - ChangeDriverRequestTime > 2000)
			{
				Log.Instance.Info((ELogModule)357, (ELogAuthor)114, "上一次请求切换驾驶员超时", default(ReadOnlySpan<(string, object)>));
				ChangeDriverRequestTime = 0L;
				return false;
			}
			return true;
		}
	}

	public static MechaPerformModel Instance => _Instance;

	public int BeginChangeDriverRequest()
	{
		int result = ++ChangeDriverRequestSeq;
		ChangeDriverRequestTime = DateTimeOffset.Now.ToUnixTimeMilliseconds();
		return result;
	}

	public bool IsCurrentChangeDriverRequest(int requestSeq)
	{
		return requestSeq == ChangeDriverRequestSeq;
	}

	public void CompleteChangeDriverRequest(int requestSeq)
	{
		if (IsCurrentChangeDriverRequest(requestSeq))
		{
			ChangeDriverRequestTime = 0L;
		}
	}

	protected override bool OnClear()
	{
		ResetChangeDriverRequestState();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ResetChangeDriverRequestState();
		return true;
	}

	private void ResetChangeDriverRequestState()
	{
		ChangeDriverRequestTime = 0L;
		ChangeDriverRequestSeq++;
	}

	public static MechaPerformModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new MechaPerformModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MechaPerformModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
