using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IICenterTextFadeOut : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECenterTextShowAnim Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECenterTextShowAnim.ShowAll;
			}
			return (ECenterTextShowAnim)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float FadeInTime
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float FadeOutTime
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IICenterTextFadeOut GetRootAsIICenterTextFadeOut(ByteBuffer _bb)
	{
		return GetRootAsIICenterTextFadeOut(_bb, default);
	}

	public static IICenterTextFadeOut GetRootAsIICenterTextFadeOut(ByteBuffer _bb, IICenterTextFadeOut obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IICenterTextFadeOut __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IICenterTextFadeOut> CreateIICenterTextFadeOut(FlatBufferBuilder builder, ECenterTextShowAnim Type = ECenterTextShowAnim.ShowAll, float FadeInTime = 0f, float FadeOutTime = 0f)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddFadeOutTime(builder, FadeOutTime);
		AddFadeInTime(builder, FadeInTime);
		AddType(builder, Type);
		return EndIICenterTextFadeOut(builder);
	}

	public static void StartIICenterTextFadeOut(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECenterTextShowAnim type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddFadeInTime(FlatBufferBuilder builder, float fadeInTime)
	{
		builder.AddFloat(1, fadeInTime, 0.0);
	}

	public static void AddFadeOutTime(FlatBufferBuilder builder, float fadeOutTime)
	{
		builder.AddFloat(2, fadeOutTime, 0.0);
	}

	public static Offset<IICenterTextFadeOut> EndIICenterTextFadeOut(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IICenterTextFadeOut>(builder.EndTable());
	}

	public IICenterTextFadeOutT UnPack()
	{
		IICenterTextFadeOutT iICenterTextFadeOutT = new IICenterTextFadeOutT();
		UnPackTo(iICenterTextFadeOutT);
		return iICenterTextFadeOutT;
	}

	public void UnPackTo(IICenterTextFadeOutT _o)
	{
		_o.Type = Type;
		_o.FadeInTime = FadeInTime;
		_o.FadeOutTime = FadeOutTime;
	}

	public static Offset<IICenterTextFadeOut> Pack(FlatBufferBuilder builder, IICenterTextFadeOutT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIICenterTextFadeOut(builder, _o.Type, _o.FadeInTime, _o.FadeOutTime);
	}
}
