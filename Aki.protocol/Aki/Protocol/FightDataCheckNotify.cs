using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FightDataCheckNotify)]
public sealed class FightDataCheckNotify : IMessage<FightDataCheckNotify>, IMessage, IEquatable<FightDataCheckNotify>, IDeepCloneable<FightDataCheckNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 7;

	private bool result_;

	public const int ChangeListFieldNumber = 5;

	private int changeList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Result
	{
		get
		{
			return result_;
		}
		set
		{
			result_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChangeList
	{
		get
		{
			return changeList_;
		}
		set
		{
			changeList_ = value;
		}
	}

	public static FightDataCheckNotify Create()
	{
		return new FightDataCheckNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FightDataCheckNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FightDataCheckNotify(FightDataCheckNotify other)
		: this()
	{
		result_ = other.result_;
		changeList_ = other.changeList_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FightDataCheckNotify Clone()
	{
		return new FightDataCheckNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FightDataCheckNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FightDataCheckNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Result != other.Result)
		{
			return false;
		}
		if (ChangeList != other.ChangeList)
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
		if (Result)
		{
			num ^= Result.GetHashCode();
		}
		if (ChangeList != 0)
		{
			num ^= ChangeList.GetHashCode();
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
		if (ChangeList != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(ChangeList);
		}
		if (Result)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(Result);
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
		if (Result)
		{
			num += 2;
		}
		if (ChangeList != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChangeList);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FightDataCheckNotify other)
	{
		if (other != null)
		{
			if (other.Result)
			{
				Result = other.Result;
			}
			if (other.ChangeList != 0)
			{
				ChangeList = other.ChangeList;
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
			case 40u:
				ChangeList = input.ReadInt32();
				break;
			case 56u:
				Result = input.ReadBool();
				break;
			}
		}
	}
}
