using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableSystem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESystem SystemType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESystem.None;
			}
			return (ESystem)__p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public bool IsEnable
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IEnableSystem GetRootAsIEnableSystem(ByteBuffer _bb)
	{
		return GetRootAsIEnableSystem(_bb, default);
	}

	public static IEnableSystem GetRootAsIEnableSystem(ByteBuffer _bb, IEnableSystem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableSystem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnableSystem> CreateIEnableSystem(FlatBufferBuilder builder, ESystem SystemType = ESystem.None, bool IsEnable = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSystemType(builder, SystemType);
		AddIsEnable(builder, IsEnable);
		return EndIEnableSystem(builder);
	}

	public static void StartIEnableSystem(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddSystemType(FlatBufferBuilder builder, ESystem systemType)
	{
		builder.AddUshort(0, (ushort)systemType, (ushort)0);
	}

	public static void AddIsEnable(FlatBufferBuilder builder, bool isEnable)
	{
		builder.AddBool(1, isEnable, false);
	}

	public static Offset<IEnableSystem> EndIEnableSystem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnableSystem>(builder.EndTable());
	}

	public IEnableSystemT UnPack()
	{
		IEnableSystemT enableSystemT = new IEnableSystemT();
		UnPackTo(enableSystemT);
		return enableSystemT;
	}

	public void UnPackTo(IEnableSystemT _o)
	{
		_o.SystemType = SystemType;
		_o.IsEnable = IsEnable;
	}

	public static Offset<IEnableSystem> Pack(FlatBufferBuilder builder, IEnableSystemT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnableSystem(builder, _o.SystemType, _o.IsEnable);
	}
}
