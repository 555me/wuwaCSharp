using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckCollectiblesDetectionAllowed : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CollectiblesDetectionId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsDetectable
	{
		get
		{
			int num = __p.__offset(8);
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

	public static ICheckCollectiblesDetectionAllowed GetRootAsICheckCollectiblesDetectionAllowed(ByteBuffer _bb)
	{
		return GetRootAsICheckCollectiblesDetectionAllowed(_bb, default);
	}

	public static ICheckCollectiblesDetectionAllowed GetRootAsICheckCollectiblesDetectionAllowed(ByteBuffer _bb, ICheckCollectiblesDetectionAllowed obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckCollectiblesDetectionAllowed __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckCollectiblesDetectionAllowed> CreateICheckCollectiblesDetectionAllowed(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int CollectiblesDetectionId = 0, bool IsDetectable = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCollectiblesDetectionId(builder, CollectiblesDetectionId);
		AddIsDetectable(builder, IsDetectable);
		AddType(builder, Type);
		return EndICheckCollectiblesDetectionAllowed(builder);
	}

	public static void StartICheckCollectiblesDetectionAllowed(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCollectiblesDetectionId(FlatBufferBuilder builder, int collectiblesDetectionId)
	{
		builder.AddInt(1, collectiblesDetectionId, 0);
	}

	public static void AddIsDetectable(FlatBufferBuilder builder, bool isDetectable)
	{
		builder.AddBool(2, isDetectable, false);
	}

	public static Offset<ICheckCollectiblesDetectionAllowed> EndICheckCollectiblesDetectionAllowed(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckCollectiblesDetectionAllowed>(builder.EndTable());
	}

	public ICheckCollectiblesDetectionAllowedT UnPack()
	{
		ICheckCollectiblesDetectionAllowedT checkCollectiblesDetectionAllowedT = new ICheckCollectiblesDetectionAllowedT();
		UnPackTo(checkCollectiblesDetectionAllowedT);
		return checkCollectiblesDetectionAllowedT;
	}

	public void UnPackTo(ICheckCollectiblesDetectionAllowedT _o)
	{
		_o.Type = Type;
		_o.CollectiblesDetectionId = CollectiblesDetectionId;
		_o.IsDetectable = IsDetectable;
	}

	public static Offset<ICheckCollectiblesDetectionAllowed> Pack(FlatBufferBuilder builder, ICheckCollectiblesDetectionAllowedT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckCollectiblesDetectionAllowed(builder, _o.Type, _o.CollectiblesDetectionId, _o.IsDetectable);
	}
}
