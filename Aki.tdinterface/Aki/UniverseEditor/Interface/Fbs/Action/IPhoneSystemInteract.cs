using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPhoneSystemInteract : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TPhoneSystemInteract InteractTypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TPhoneSystemInteract.NONE;
			}
			return (TPhoneSystemInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IPhoneSystemInteract GetRootAsIPhoneSystemInteract(ByteBuffer _bb)
	{
		return GetRootAsIPhoneSystemInteract(_bb, default);
	}

	public static IPhoneSystemInteract GetRootAsIPhoneSystemInteract(ByteBuffer _bb, IPhoneSystemInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhoneSystemInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? InteractType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDeletePhoneMessage InteractTypeAsIDeletePhoneMessage()
	{
		return this.InteractType<IDeletePhoneMessage>().Value;
	}

	public IFlowOpenPhoneMessage InteractTypeAsIFlowOpenPhoneMessage()
	{
		return this.InteractType<IFlowOpenPhoneMessage>().Value;
	}

	public IOpenPhoneMessageBoard InteractTypeAsIOpenPhoneMessageBoard()
	{
		return this.InteractType<IOpenPhoneMessageBoard>().Value;
	}

	public ISendPhoneMessage InteractTypeAsISendPhoneMessage()
	{
		return this.InteractType<ISendPhoneMessage>().Value;
	}
}
