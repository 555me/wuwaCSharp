using System;
using Aki.Protocol;

namespace CSharpScript.Game.ServerStorage.Container;

public class ServerStorageLong : ServerStorageValueEntry<long?>
{
	public ServerStorageLong(EClientStorageSystemIdType key)
		: base(key)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	}

	public override void Serialize(ClientStorageInfo info)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (info.LongData == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("key", Key);
			buffer[1] = ("info", info);
			instance.Error((ELogModule)182, (ELogAuthor)59, "ServerStorageLong Serialize error, Proto_LongData is null", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Data = info.LongData.Data;
		}
	}

	public override ClientStorageInfo? Deserialize()
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected I4, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected Obj, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (!Data.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("key", Key);
			buffer[1] = ("Data", Data);
			instance.Error((ELogModule)182, (ELogAuthor)59, "ServerStorageLong Deserialize error, Data is null", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		ClientStorageInfo val = ServerStorageUtil.CreateDefaultStorageInfo((int)Key);
		val.LongData = new ClientStorageLongData
		{
			Data = Data.Value
		};
		return val;
	}
}
