using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRenderFlag : IFlatbufferObject
{
	private Struct __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERenderFlagType Type => (ERenderFlagType)__p.bb.Get(__p.bb_pos);

	public bool Enable => __p.bb.Get(__p.bb_pos + 1) != 0;

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Struct(_i, _bb);
	}

	public IRenderFlag __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRenderFlag> CreateIRenderFlag(FlatBufferBuilder builder, ERenderFlagType Type, bool Enable)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		builder.Prep(1, 2);
		builder.PutBool(Enable);
		builder.PutByte((byte)Type);
		return new Offset<IRenderFlag>(builder.Offset);
	}

	public IRenderFlagT UnPack()
	{
		IRenderFlagT renderFlagT = new IRenderFlagT();
		UnPackTo(renderFlagT);
		return renderFlagT;
	}

	public void UnPackTo(IRenderFlagT _o)
	{
		_o.Type = Type;
		_o.Enable = Enable;
	}

	public static Offset<IRenderFlag> Pack(FlatBufferBuilder builder, IRenderFlagT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRenderFlag(builder, _o.Type, _o.Enable);
	}
}
