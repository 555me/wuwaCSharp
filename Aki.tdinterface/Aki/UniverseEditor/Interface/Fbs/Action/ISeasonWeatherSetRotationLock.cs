using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISeasonWeatherSetRotationLock : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsLocked
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISeasonWeatherSetRotationLock GetRootAsISeasonWeatherSetRotationLock(ByteBuffer _bb)
	{
		return GetRootAsISeasonWeatherSetRotationLock(_bb, default);
	}

	public static ISeasonWeatherSetRotationLock GetRootAsISeasonWeatherSetRotationLock(ByteBuffer _bb, ISeasonWeatherSetRotationLock obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISeasonWeatherSetRotationLock __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISeasonWeatherSetRotationLock> CreateISeasonWeatherSetRotationLock(FlatBufferBuilder builder, bool IsLocked = false)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddIsLocked(builder, IsLocked);
		return EndISeasonWeatherSetRotationLock(builder);
	}

	public static void StartISeasonWeatherSetRotationLock(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddIsLocked(FlatBufferBuilder builder, bool isLocked)
	{
		builder.AddBool(0, isLocked, false);
	}

	public static Offset<ISeasonWeatherSetRotationLock> EndISeasonWeatherSetRotationLock(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISeasonWeatherSetRotationLock>(builder.EndTable());
	}

	public ISeasonWeatherSetRotationLockT UnPack()
	{
		ISeasonWeatherSetRotationLockT seasonWeatherSetRotationLockT = new ISeasonWeatherSetRotationLockT();
		UnPackTo(seasonWeatherSetRotationLockT);
		return seasonWeatherSetRotationLockT;
	}

	public void UnPackTo(ISeasonWeatherSetRotationLockT _o)
	{
		_o.IsLocked = IsLocked;
	}

	public static Offset<ISeasonWeatherSetRotationLock> Pack(FlatBufferBuilder builder, ISeasonWeatherSetRotationLockT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISeasonWeatherSetRotationLock(builder, _o.IsLocked);
	}
}
