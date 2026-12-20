using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TowerGuideActivityRewardRequest)]
public sealed class TowerGuideActivityRewardRequest : IMessage<TowerGuideActivityRewardRequest>, IMessage, IEquatable<TowerGuideActivityRewardRequest>, IDeepCloneable<TowerGuideActivityRewardRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TowerGuideIdFieldNumber = 2;

	private int towerGuideId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TowerGuideId
	{
		get
		{
			return towerGuideId_;
		}
		set
		{
			towerGuideId_ = value;
		}
	}

	public static TowerGuideActivityRewardRequest Create()
	{
		return new TowerGuideActivityRewardRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerGuideActivityRewardRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerGuideActivityRewardRequest(TowerGuideActivityRewardRequest other)
		: this()
	{
		towerGuideId_ = other.towerGuideId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerGuideActivityRewardRequest Clone()
	{
		return new TowerGuideActivityRewardRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TowerGuideActivityRewardRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TowerGuideActivityRewardRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TowerGuideId != other.TowerGuideId)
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
		if (TowerGuideId != 0)
		{
			num ^= TowerGuideId.GetHashCode();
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
		if (TowerGuideId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(TowerGuideId);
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
		if (TowerGuideId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TowerGuideId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TowerGuideActivityRewardRequest other)
	{
		if (other != null)
		{
			if (other.TowerGuideId != 0)
			{
				TowerGuideId = other.TowerGuideId;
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
				TowerGuideId = input.ReadInt32();
			}
		}
	}
}
