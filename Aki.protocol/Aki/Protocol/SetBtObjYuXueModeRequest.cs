using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SetBtObjYuXueModeRequest)]
public sealed class SetBtObjYuXueModeRequest : IMessage<SetBtObjYuXueModeRequest>, IMessage, IEquatable<SetBtObjYuXueModeRequest>, IDeepCloneable<SetBtObjYuXueModeRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BtTypeFieldNumber = 5;

	private BtType btType_;

	public const int BtObjIdFieldNumber = 10;

	private int btObjId_;

	public const int BtObjSettingFieldNumber = 1;

	private int btObjSetting_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BtType BtType
	{
		get
		{
			return btType_;
		}
		set
		{
			btType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BtObjId
	{
		get
		{
			return btObjId_;
		}
		set
		{
			btObjId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BtObjSetting
	{
		get
		{
			return btObjSetting_;
		}
		set
		{
			btObjSetting_ = value;
		}
	}

	public static SetBtObjYuXueModeRequest Create()
	{
		return new SetBtObjYuXueModeRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SetBtObjYuXueModeRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SetBtObjYuXueModeRequest(SetBtObjYuXueModeRequest other)
		: this()
	{
		btType_ = other.btType_;
		btObjId_ = other.btObjId_;
		btObjSetting_ = other.btObjSetting_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SetBtObjYuXueModeRequest Clone()
	{
		return new SetBtObjYuXueModeRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SetBtObjYuXueModeRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SetBtObjYuXueModeRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BtType != other.BtType)
		{
			return false;
		}
		if (BtObjId != other.BtObjId)
		{
			return false;
		}
		if (BtObjSetting != other.BtObjSetting)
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
		if (BtType != BtType.Invalid)
		{
			num ^= BtType.GetHashCode();
		}
		if (BtObjId != 0)
		{
			num ^= BtObjId.GetHashCode();
		}
		if (BtObjSetting != 0)
		{
			num ^= BtObjSetting.GetHashCode();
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
		if (BtObjSetting != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(BtObjSetting);
		}
		if (BtType != BtType.Invalid)
		{
			output.WriteRawTag((byte)40);
			output.WriteEnum((int)BtType);
		}
		if (BtObjId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(BtObjId);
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
		if (BtType != BtType.Invalid)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BtType);
		}
		if (BtObjId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BtObjId);
		}
		if (BtObjSetting != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BtObjSetting);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SetBtObjYuXueModeRequest other)
	{
		if (other != null)
		{
			if (other.BtType != BtType.Invalid)
			{
				BtType = other.BtType;
			}
			if (other.BtObjId != 0)
			{
				BtObjId = other.BtObjId;
			}
			if (other.BtObjSetting != 0)
			{
				BtObjSetting = other.BtObjSetting;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
				BtObjSetting = input.ReadInt32();
				break;
			case 40u:
				BtType = (BtType)input.ReadEnum();
				break;
			case 80u:
				BtObjId = input.ReadInt32();
				break;
			}
		}
	}
}
