using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FRUnitOperateAction : IMessage<FRUnitOperateAction>, IMessage, IEquatable<FRUnitOperateAction>, IDeepCloneable<FRUnitOperateAction>, IBufferMessage
{
	private static readonly MessageParser<FRUnitOperateAction> _parser = new MessageParser<FRUnitOperateAction>((Func<FRUnitOperateAction>)(() => new FRUnitOperateAction()));

	private UnknownFieldSet _unknownFields;

	public const int OpTypeFieldNumber = 1;

	private FRUnitOperate opType_;

	public const int UnitTypeFieldNumber = 2;

	private FloroRanchActionUnitType unitType_;

	public const int PhantomFieldNumber = 3;

	private FloroRanchPlayUnit phantom_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FRUnitOperateAction> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRUnitOperate OpType
	{
		get
		{
			return opType_;
		}
		set
		{
			opType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchActionUnitType UnitType
	{
		get
		{
			return unitType_;
		}
		set
		{
			unitType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayUnit Phantom
	{
		get
		{
			return phantom_;
		}
		set
		{
			phantom_ = value;
		}
	}

	public static FRUnitOperateAction Create()
	{
		return new FRUnitOperateAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRUnitOperateAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRUnitOperateAction(FRUnitOperateAction other)
		: this()
	{
		opType_ = other.opType_;
		unitType_ = other.unitType_;
		phantom_ = ((other.phantom_ != null) ? other.phantom_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRUnitOperateAction Clone()
	{
		return new FRUnitOperateAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FRUnitOperateAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FRUnitOperateAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (OpType != other.OpType)
		{
			return false;
		}
		if (UnitType != other.UnitType)
		{
			return false;
		}
		if (!object.Equals(Phantom, other.Phantom))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OpType != FRUnitOperate.UnitOpAdd)
		{
			num ^= OpType.GetHashCode();
		}
		if (UnitType != FloroRanchActionUnitType.Terrain)
		{
			num ^= UnitType.GetHashCode();
		}
		if (phantom_ != null)
		{
			num ^= Phantom.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (OpType != FRUnitOperate.UnitOpAdd)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)OpType);
		}
		if (UnitType != FloroRanchActionUnitType.Terrain)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)UnitType);
		}
		if (phantom_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)Phantom);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OpType != FRUnitOperate.UnitOpAdd)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OpType);
		}
		if (UnitType != FloroRanchActionUnitType.Terrain)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)UnitType);
		}
		if (phantom_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Phantom);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FRUnitOperateAction other)
	{
		if (other == null)
		{
			return;
		}
		if (other.OpType != FRUnitOperate.UnitOpAdd)
		{
			OpType = other.OpType;
		}
		if (other.UnitType != FloroRanchActionUnitType.Terrain)
		{
			UnitType = other.UnitType;
		}
		if (other.phantom_ != null)
		{
			if (phantom_ == null)
			{
				Phantom = new FloroRanchPlayUnit();
			}
			Phantom.MergeFrom(other.Phantom);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				OpType = (FRUnitOperate)input.ReadEnum();
				break;
			case 16u:
				UnitType = (FloroRanchActionUnitType)input.ReadEnum();
				break;
			case 26u:
				if (phantom_ == null)
				{
					Phantom = new FloroRanchPlayUnit();
				}
				input.ReadMessage((IMessage)(object)Phantom);
				break;
			}
		}
	}
}
