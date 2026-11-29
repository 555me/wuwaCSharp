using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorFightRefreshCollectionTimesChangeNotify)]
public sealed class MotorFightRefreshCollectionTimesChangeNotify : IMessage<MotorFightRefreshCollectionTimesChangeNotify>, IMessage, IEquatable<MotorFightRefreshCollectionTimesChangeNotify>, IDeepCloneable<MotorFightRefreshCollectionTimesChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RefreshCollectionTimesFieldNumber = 2;

	private int refreshCollectionTimes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RefreshCollectionTimes
	{
		get
		{
			return refreshCollectionTimes_;
		}
		set
		{
			refreshCollectionTimes_ = value;
		}
	}

	public static MotorFightRefreshCollectionTimesChangeNotify Create()
	{
		return new MotorFightRefreshCollectionTimesChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightRefreshCollectionTimesChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightRefreshCollectionTimesChangeNotify(MotorFightRefreshCollectionTimesChangeNotify other)
		: this()
	{
		refreshCollectionTimes_ = other.refreshCollectionTimes_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightRefreshCollectionTimesChangeNotify Clone()
	{
		return new MotorFightRefreshCollectionTimesChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorFightRefreshCollectionTimesChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorFightRefreshCollectionTimesChangeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RefreshCollectionTimes != other.RefreshCollectionTimes)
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
		if (RefreshCollectionTimes != 0)
		{
			num ^= RefreshCollectionTimes.GetHashCode();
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
		if (RefreshCollectionTimes != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RefreshCollectionTimes);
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
		if (RefreshCollectionTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RefreshCollectionTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorFightRefreshCollectionTimesChangeNotify other)
	{
		if (other != null)
		{
			if (other.RefreshCollectionTimes != 0)
			{
				RefreshCollectionTimes = other.RefreshCollectionTimes;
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
			if (num != 16)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				RefreshCollectionTimes = input.ReadInt32();
			}
		}
	}
}
