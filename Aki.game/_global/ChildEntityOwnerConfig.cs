using System;
using System.Collections.Generic;
using Aki.Config;
using Google.FlatBuffers;

[Config(0)]
public class ChildEntityOwnerConfig : ConfigBase
{
	private const string DbName = "db_childentityownerdata.db";

	private const string Query = "select BinData from `ChildEntityOwnerData` where Guid=?";

	private int handleId;

	private static ChildEntityOwnerConfig? _Instance;

	public static ChildEntityOwnerConfig Instance => _Instance;

	protected override bool OnClear()
	{
		handleId = 0;
		return ((ConfigBase)this).OnClear();
	}

	public (bool Success, Nullable Data) GetChildEntityOwnerConfig(string guid)
	{
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected Obj, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		if (handleId <= 0)
		{
			handleId = ConfigCommon.InitDataStatement(handleId, "db_childentityownerdata.db", "select BinData from `ChildEntityOwnerData` where Guid=?");
		}
		LogList<(string, object)> val = new LogList<(string, object)>();
		((List<(string, object)>)(object)val).Add(("Guid", (object)guid));
		if (!ConfigCommon.CheckStatement(handleId, val))
		{
			return (Success: false, Data: null);
		}
		if (!ConfigCommon.BindString(handleId, 1, guid, val))
		{
			ConfigCommon.Reset(handleId, val);
			return (Success: false, Data: null);
		}
		int num = ConfigCommon.Step(handleId, false, val);
		if (num <= 0)
		{
			bool flag = ConfigCommon.Reset(handleId, val);
			return (Success: (num == 0) & flag, Data: null);
		}
		(bool, byte[]) value = ConfigCommon.GetValue(handleId, 0, val);
		bool item = value.Item1;
		byte[] item2 = value.Item2;
		bool flag2 = ConfigCommon.Reset(handleId, val);
		if (!item || item2 == null || !flag2)
		{
			return (Success: false, Data: null);
		}
		return (Success: true, Data: ChildEntityOwnerData.GetRootAsChildEntityOwnerData(new ByteBuffer(item2)));
	}

	public static ChildEntityOwnerConfig GetOrCreateInstance()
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
		_Instance = new ChildEntityOwnerConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ChildEntityOwnerConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
