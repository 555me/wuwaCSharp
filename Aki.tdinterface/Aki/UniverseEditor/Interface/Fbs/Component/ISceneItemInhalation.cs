using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISceneItemInhalation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInhalationPerformanceType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInhalationPerformanceType.Role;
			}
			return (EInhalationPerformanceType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISceneItemInhalation GetRootAsISceneItemInhalation(ByteBuffer _bb)
	{
		return GetRootAsISceneItemInhalation(_bb, default);
	}

	public static ISceneItemInhalation GetRootAsISceneItemInhalation(ByteBuffer _bb, ISceneItemInhalation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneItemInhalation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISceneItemInhalation> CreateISceneItemInhalation(FlatBufferBuilder builder, EInhalationPerformanceType Type = EInhalationPerformanceType.Role)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISceneItemInhalation(builder);
	}

	public static void StartISceneItemInhalation(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EInhalationPerformanceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISceneItemInhalation> EndISceneItemInhalation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneItemInhalation>(builder.EndTable());
	}

	public ISceneItemInhalationT UnPack()
	{
		ISceneItemInhalationT sceneItemInhalationT = new ISceneItemInhalationT();
		UnPackTo(sceneItemInhalationT);
		return sceneItemInhalationT;
	}

	public void UnPackTo(ISceneItemInhalationT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISceneItemInhalation> Pack(FlatBufferBuilder builder, ISceneItemInhalationT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISceneItemInhalation(builder, _o.Type);
	}
}
