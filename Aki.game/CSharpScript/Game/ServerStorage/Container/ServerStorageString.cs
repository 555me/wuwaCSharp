using System;
using Aki.Protocol;

namespace CSharpScript.Game.ServerStorage.Container;

public class ServerStorageString : ServerStorageValueEntry<string>
{
	public ServerStorageString(EClientStorageSystemIdType key)
		: base(key)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	}

	public override void Serialize(ClientStorageInfo info)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (info.StringData == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("key", Key);
			buffer[1] = ("info", info);
			instance.Error((ELogModule)185, (ELogAuthor)59, "ServerStorageString Serialize error, Proto_StringData is null", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Data = info.StringData.Data;
		}
	}

	public override ClientStorageInfo? Deserialize()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected I4, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			Log.Instance.Error((ELogModule)185, (ELogAuthor)59, "ServerStorageString Deserialize error, Data is null", new ReadOnlySpan<(string, object)>(("key", (object)Key)));
			return null;
		}
		ClientStorageInfo val = ServerStorageUtil.CreateDefaultStorageInfo((int)Key);
		val.StringData = new ClientStorageStringData
		{
			Data = Data
		};
		return val;
	}
}
