using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CiacconaInspirationPbData : IMessage<CiacconaInspirationPbData>, IMessage, IEquatable<CiacconaInspirationPbData>, IDeepCloneable<CiacconaInspirationPbData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InspirationFieldNumber = 1;

	private int inspiration_;

	public const int RefreshTimeFieldNumber = 2;

	private long refreshTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Inspiration
	{
		get
		{
			return inspiration_;
		}
		set
		{
			inspiration_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long RefreshTime
	{
		get
		{
			return refreshTime_;
		}
		set
		{
			refreshTime_ = value;
		}
	}

	public static CiacconaInspirationPbData Create()
	{
		return new CiacconaInspirationPbData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CiacconaInspirationPbData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CiacconaInspirationPbData(CiacconaInspirationPbData other)
		: this()
	{
		inspiration_ = other.inspiration_;
		refreshTime_ = other.refreshTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CiacconaInspirationPbData Clone()
	{
		return new CiacconaInspirationPbData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CiacconaInspirationPbData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CiacconaInspirationPbData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Inspiration != other.Inspiration)
		{
			return false;
		}
		if (RefreshTime != other.RefreshTime)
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
		if (Inspiration != 0)
		{
			num ^= Inspiration.GetHashCode();
		}
		if (RefreshTime != 0L)
		{
			num ^= RefreshTime.GetHashCode();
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
		if (Inspiration != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Inspiration);
		}
		if (RefreshTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(RefreshTime);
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
		if (Inspiration != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Inspiration);
		}
		if (RefreshTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RefreshTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CiacconaInspirationPbData other)
	{
		if (other != null)
		{
			if (other.Inspiration != 0)
			{
				Inspiration = other.Inspiration;
			}
			if (other.RefreshTime != 0L)
			{
				RefreshTime = other.RefreshTime;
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
				Inspiration = input.ReadInt32();
				break;
			case 16u:
				RefreshTime = input.ReadInt64();
				break;
			}
		}
	}
}
