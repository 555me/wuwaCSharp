using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPrefabCompTransformItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsAbsolute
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

	public IVectorInfo? Value
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPrefabCompTransformItem GetRootAsIPrefabCompTransformItem(ByteBuffer _bb)
	{
		return GetRootAsIPrefabCompTransformItem(_bb, default);
	}

	public static IPrefabCompTransformItem GetRootAsIPrefabCompTransformItem(ByteBuffer _bb, IPrefabCompTransformItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPrefabCompTransformItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPrefabCompTransformItem> CreateIPrefabCompTransformItem(FlatBufferBuilder builder, bool IsAbsolute = false, Offset<IVectorInfo> ValueOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddValue(builder, ValueOffset);
		AddIsAbsolute(builder, IsAbsolute);
		return EndIPrefabCompTransformItem(builder);
	}

	public static void StartIPrefabCompTransformItem(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddIsAbsolute(FlatBufferBuilder builder, bool isAbsolute)
	{
		builder.AddBool(0, isAbsolute, false);
	}

	public static void AddValue(FlatBufferBuilder builder, Offset<IVectorInfo> valueOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, valueOffset.Value, 0);
	}

	public static Offset<IPrefabCompTransformItem> EndIPrefabCompTransformItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPrefabCompTransformItem>(builder.EndTable());
	}

	public IPrefabCompTransformItemT UnPack()
	{
		IPrefabCompTransformItemT prefabCompTransformItemT = new IPrefabCompTransformItemT();
		UnPackTo(prefabCompTransformItemT);
		return prefabCompTransformItemT;
	}

	public void UnPackTo(IPrefabCompTransformItemT _o)
	{
		_o.IsAbsolute = IsAbsolute;
		_o.Value = (Value.HasValue ? Value.Value.UnPack() : null);
	}

	public static Offset<IPrefabCompTransformItem> Pack(FlatBufferBuilder builder, IPrefabCompTransformItemT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> valueOffset = ((_o.Value == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Value));
		return CreateIPrefabCompTransformItem(builder, _o.IsAbsolute, valueOffset);
	}
}
