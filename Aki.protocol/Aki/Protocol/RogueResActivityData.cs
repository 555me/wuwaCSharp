using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueResActivityData : IMessage<RogueResActivityData>, IMessage, IEquatable<RogueResActivityData>, IDeepCloneable<RogueResActivityData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RogueResSeasonDataFieldNumber = 1;

	private static readonly FieldCodec<RogueResSeasonData> _repeated_rogueResSeasonData_codec = FieldCodec.ForMessage<RogueResSeasonData>(10u, Aki.Protocol.RogueResSeasonData.Parser);

	private readonly RepeatedField<RogueResSeasonData> rogueResSeasonData_ = new RepeatedField<RogueResSeasonData>();

	public const int RogueResGlobalInfoFieldNumber = 2;

	private RogueResGlobalInfo rogueResGlobalInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RogueResSeasonData> RogueResSeasonData => rogueResSeasonData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResGlobalInfo RogueResGlobalInfo
	{
		get
		{
			return rogueResGlobalInfo_;
		}
		set
		{
			rogueResGlobalInfo_ = value;
		}
	}

	public static RogueResActivityData Create()
	{
		return new RogueResActivityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResActivityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResActivityData(RogueResActivityData other)
		: this()
	{
		rogueResSeasonData_ = other.rogueResSeasonData_.Clone();
		rogueResGlobalInfo_ = ((other.rogueResGlobalInfo_ != null) ? other.rogueResGlobalInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResActivityData Clone()
	{
		return new RogueResActivityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueResActivityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResActivityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!rogueResSeasonData_.Equals(other.rogueResSeasonData_))
		{
			return false;
		}
		if (!object.Equals(RogueResGlobalInfo, other.RogueResGlobalInfo))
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
		num ^= ((object)rogueResSeasonData_).GetHashCode();
		if (rogueResGlobalInfo_ != null)
		{
			num ^= RogueResGlobalInfo.GetHashCode();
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
		rogueResSeasonData_.WriteTo(ref output, _repeated_rogueResSeasonData_codec);
		if (rogueResGlobalInfo_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)RogueResGlobalInfo);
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
		num += rogueResSeasonData_.CalculateSize(_repeated_rogueResSeasonData_codec);
		if (rogueResGlobalInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueResGlobalInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResActivityData other)
	{
		if (other == null)
		{
			return;
		}
		rogueResSeasonData_.Add((IEnumerable<RogueResSeasonData>)other.rogueResSeasonData_);
		if (other.rogueResGlobalInfo_ != null)
		{
			if (rogueResGlobalInfo_ == null)
			{
				RogueResGlobalInfo = new RogueResGlobalInfo();
			}
			RogueResGlobalInfo.MergeFrom(other.RogueResGlobalInfo);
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
			case 10u:
				rogueResSeasonData_.AddEntriesFrom(ref input, _repeated_rogueResSeasonData_codec);
				break;
			case 18u:
				if (rogueResGlobalInfo_ == null)
				{
					RogueResGlobalInfo = new RogueResGlobalInfo();
				}
				input.ReadMessage((IMessage)(object)RogueResGlobalInfo);
				break;
			}
		}
	}
}
