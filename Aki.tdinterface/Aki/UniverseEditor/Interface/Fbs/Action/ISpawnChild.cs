using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISpawnChild : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string TemplateGuid
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public ITransform? Transform
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ITransform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISpawnChild GetRootAsISpawnChild(ByteBuffer _bb)
	{
		return GetRootAsISpawnChild(_bb, default);
	}

	public static ISpawnChild GetRootAsISpawnChild(ByteBuffer _bb, ISpawnChild obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpawnChild __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTemplateGuidBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTemplateGuidArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ISpawnChild> CreateISpawnChild(FlatBufferBuilder builder, StringOffset TemplateGuidOffset = default(StringOffset), Offset<ITransform> TransformOffset = default(Offset<ITransform>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTransform(builder, TransformOffset);
		AddTemplateGuid(builder, TemplateGuidOffset);
		return EndISpawnChild(builder);
	}

	public static void StartISpawnChild(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTemplateGuid(FlatBufferBuilder builder, StringOffset templateGuidOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, templateGuidOffset.Value, 0);
	}

	public static void AddTransform(FlatBufferBuilder builder, Offset<ITransform> transformOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, transformOffset.Value, 0);
	}

	public static Offset<ISpawnChild> EndISpawnChild(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpawnChild>(builder.EndTable());
	}

	public ISpawnChildT UnPack()
	{
		ISpawnChildT spawnChildT = new ISpawnChildT();
		UnPackTo(spawnChildT);
		return spawnChildT;
	}

	public void UnPackTo(ISpawnChildT _o)
	{
		_o.TemplateGuid = TemplateGuid;
		_o.Transform = (Transform.HasValue ? Transform.Value.UnPack() : null);
	}

	public static Offset<ISpawnChild> Pack(FlatBufferBuilder builder, ISpawnChildT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset templateGuidOffset = ((_o.TemplateGuid == null) ? default(StringOffset) : builder.CreateString(_o.TemplateGuid));
		Offset<ITransform> transformOffset = ((_o.Transform == null) ? default(Offset<ITransform>) : ITransform.Pack(builder, _o.Transform));
		return CreateISpawnChild(builder, templateGuidOffset, transformOffset);
	}
}
