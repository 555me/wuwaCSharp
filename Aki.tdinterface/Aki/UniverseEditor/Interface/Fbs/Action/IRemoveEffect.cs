using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRemoveEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IRemoveScreenEffect? RemoveEffectConfig
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IRemoveScreenEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRemoveEffect GetRootAsIRemoveEffect(ByteBuffer _bb)
	{
		return GetRootAsIRemoveEffect(_bb, default);
	}

	public static IRemoveEffect GetRootAsIRemoveEffect(ByteBuffer _bb, IRemoveEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRemoveEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRemoveEffect> CreateIRemoveEffect(FlatBufferBuilder builder, Offset<IRemoveScreenEffect> RemoveEffectConfigOffset = default(Offset<IRemoveScreenEffect>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddRemoveEffectConfig(builder, RemoveEffectConfigOffset);
		return EndIRemoveEffect(builder);
	}

	public static void StartIRemoveEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddRemoveEffectConfig(FlatBufferBuilder builder, Offset<IRemoveScreenEffect> removeEffectConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, removeEffectConfigOffset.Value, 0);
	}

	public static Offset<IRemoveEffect> EndIRemoveEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRemoveEffect>(builder.EndTable());
	}

	public IRemoveEffectT UnPack()
	{
		IRemoveEffectT removeEffectT = new IRemoveEffectT();
		UnPackTo(removeEffectT);
		return removeEffectT;
	}

	public void UnPackTo(IRemoveEffectT _o)
	{
		_o.RemoveEffectConfig = (RemoveEffectConfig.HasValue ? RemoveEffectConfig.Value.UnPack() : null);
	}

	public static Offset<IRemoveEffect> Pack(FlatBufferBuilder builder, IRemoveEffectT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IRemoveScreenEffect> removeEffectConfigOffset = ((_o.RemoveEffectConfig == null) ? default(Offset<IRemoveScreenEffect>) : IRemoveScreenEffect.Pack(builder, _o.RemoveEffectConfig));
		return CreateIRemoveEffect(builder, removeEffectConfigOffset);
	}
}
