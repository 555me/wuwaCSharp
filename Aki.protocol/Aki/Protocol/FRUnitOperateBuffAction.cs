using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FRUnitOperateBuffAction : IMessage<FRUnitOperateBuffAction>, IMessage, IEquatable<FRUnitOperateBuffAction>, IDeepCloneable<FRUnitOperateBuffAction>, IBufferMessage
{
	private static readonly MessageParser<FRUnitOperateBuffAction> _parser = new MessageParser<FRUnitOperateBuffAction>((Func<FRUnitOperateBuffAction>)(() => new FRUnitOperateBuffAction()));

	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 1;

	private FRBuffOperate type_;

	public const int TargetUnitIncIdFieldNumber = 2;

	private int targetUnitIncId_;

	public const int BuffFieldNumber = 3;

	private FloroRanchPlayBuff buff_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FRUnitOperateBuffAction> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRBuffOperate Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetUnitIncId
	{
		get
		{
			return targetUnitIncId_;
		}
		set
		{
			targetUnitIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayBuff Buff
	{
		get
		{
			return buff_;
		}
		set
		{
			buff_ = value;
		}
	}

	public static FRUnitOperateBuffAction Create()
	{
		return new FRUnitOperateBuffAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRUnitOperateBuffAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRUnitOperateBuffAction(FRUnitOperateBuffAction other)
		: this()
	{
		type_ = other.type_;
		targetUnitIncId_ = other.targetUnitIncId_;
		buff_ = ((other.buff_ != null) ? other.buff_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FRUnitOperateBuffAction Clone()
	{
		return new FRUnitOperateBuffAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FRUnitOperateBuffAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FRUnitOperateBuffAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (TargetUnitIncId != other.TargetUnitIncId)
		{
			return false;
		}
		if (!object.Equals(Buff, other.Buff))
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
		if (Type != FRBuffOperate.BuffOpAdd)
		{
			num ^= Type.GetHashCode();
		}
		if (TargetUnitIncId != 0)
		{
			num ^= TargetUnitIncId.GetHashCode();
		}
		if (buff_ != null)
		{
			num ^= Buff.GetHashCode();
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
		if (Type != FRBuffOperate.BuffOpAdd)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)Type);
		}
		if (TargetUnitIncId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(TargetUnitIncId);
		}
		if (buff_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)Buff);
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
		if (Type != FRBuffOperate.BuffOpAdd)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (TargetUnitIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetUnitIncId);
		}
		if (buff_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Buff);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FRUnitOperateBuffAction other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Type != FRBuffOperate.BuffOpAdd)
		{
			Type = other.Type;
		}
		if (other.TargetUnitIncId != 0)
		{
			TargetUnitIncId = other.TargetUnitIncId;
		}
		if (other.buff_ != null)
		{
			if (buff_ == null)
			{
				Buff = new FloroRanchPlayBuff();
			}
			Buff.MergeFrom(other.Buff);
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
				Type = (FRBuffOperate)input.ReadEnum();
				break;
			case 16u:
				TargetUnitIncId = input.ReadInt32();
				break;
			case 26u:
				if (buff_ == null)
				{
					Buff = new FloroRanchPlayBuff();
				}
				input.ReadMessage((IMessage)(object)Buff);
				break;
			}
		}
	}
}
