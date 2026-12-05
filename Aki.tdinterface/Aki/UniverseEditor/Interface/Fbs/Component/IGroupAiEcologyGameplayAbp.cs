using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGroupAiEcologyGameplayAbp : IFlatbufferObject
{
	private Struct __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGroupAiEcologyGameplayType GameplayType => (EGroupAiEcologyGameplayType)__p.bb.Get(__p.bb_pos);

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Struct(_i, _bb);
	}

	public IGroupAiEcologyGameplayAbp __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGroupAiEcologyGameplayAbp> CreateIGroupAiEcologyGameplayAbp(FlatBufferBuilder builder, EGroupAiEcologyGameplayType GameplayType)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		builder.Prep(1, 1);
		builder.PutByte((byte)GameplayType);
		return new Offset<IGroupAiEcologyGameplayAbp>(builder.Offset);
	}

	public IGroupAiEcologyGameplayAbpT UnPack()
	{
		IGroupAiEcologyGameplayAbpT groupAiEcologyGameplayAbpT = new IGroupAiEcologyGameplayAbpT();
		UnPackTo(groupAiEcologyGameplayAbpT);
		return groupAiEcologyGameplayAbpT;
	}

	public void UnPackTo(IGroupAiEcologyGameplayAbpT _o)
	{
		_o.GameplayType = GameplayType;
	}

	public static Offset<IGroupAiEcologyGameplayAbp> Pack(FlatBufferBuilder builder, IGroupAiEcologyGameplayAbpT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGroupAiEcologyGameplayAbp(builder, _o.GameplayType);
	}
}
