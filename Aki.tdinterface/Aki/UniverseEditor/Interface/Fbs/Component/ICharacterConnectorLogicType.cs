using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICharacterConnectorLogicType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECharacterConnectorLogicType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECharacterConnectorLogicType.Range;
			}
			return (ECharacterConnectorLogicType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConnectorEffectConfig? EffectConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConnectorEffectConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static ICharacterConnectorLogicType GetRootAsICharacterConnectorLogicType(ByteBuffer _bb)
	{
		return GetRootAsICharacterConnectorLogicType(_bb, default);
	}

	public static ICharacterConnectorLogicType GetRootAsICharacterConnectorLogicType(ByteBuffer _bb, ICharacterConnectorLogicType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICharacterConnectorLogicType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
