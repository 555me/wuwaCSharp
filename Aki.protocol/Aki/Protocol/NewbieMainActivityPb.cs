using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NewbieMainActivityPb : IMessage<NewbieMainActivityPb>, IMessage, IEquatable<NewbieMainActivityPb>, IDeepCloneable<NewbieMainActivityPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int NewbieMainTabsFieldNumber = 2;

	private static readonly FieldCodec<NewbieMainTabPb> _repeated_newbieMainTabs_codec = FieldCodec.ForMessage<NewbieMainTabPb>(18u, NewbieMainTabPb.Parser);

	private readonly RepeatedField<NewbieMainTabPb> newbieMainTabs_ = new RepeatedField<NewbieMainTabPb>();

	public const int TakenScoreRewardIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_takenScoreRewardIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> takenScoreRewardIds_ = new RepeatedField<int>();

	public const int ProgressScoreFieldNumber = 4;

	private int progressScore_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NewbieMainTabPb> NewbieMainTabs => newbieMainTabs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> TakenScoreRewardIds => takenScoreRewardIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ProgressScore
	{
		get
		{
			return progressScore_;
		}
		set
		{
			progressScore_ = value;
		}
	}

	public static NewbieMainActivityPb Create()
	{
		return new NewbieMainActivityPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieMainActivityPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieMainActivityPb(NewbieMainActivityPb other)
		: this()
	{
		newbieMainTabs_ = other.newbieMainTabs_.Clone();
		takenScoreRewardIds_ = other.takenScoreRewardIds_.Clone();
		progressScore_ = other.progressScore_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewbieMainActivityPb Clone()
	{
		return new NewbieMainActivityPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewbieMainActivityPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewbieMainActivityPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!newbieMainTabs_.Equals(other.newbieMainTabs_))
		{
			return false;
		}
		if (!takenScoreRewardIds_.Equals(other.takenScoreRewardIds_))
		{
			return false;
		}
		if (ProgressScore != other.ProgressScore)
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
		num ^= ((object)newbieMainTabs_).GetHashCode();
		num ^= ((object)takenScoreRewardIds_).GetHashCode();
		if (ProgressScore != 0)
		{
			num ^= ProgressScore.GetHashCode();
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
		newbieMainTabs_.WriteTo(ref output, _repeated_newbieMainTabs_codec);
		takenScoreRewardIds_.WriteTo(ref output, _repeated_takenScoreRewardIds_codec);
		if (ProgressScore != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ProgressScore);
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
		num += newbieMainTabs_.CalculateSize(_repeated_newbieMainTabs_codec);
		num += takenScoreRewardIds_.CalculateSize(_repeated_takenScoreRewardIds_codec);
		if (ProgressScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ProgressScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewbieMainActivityPb other)
	{
		if (other != null)
		{
			newbieMainTabs_.Add((IEnumerable<NewbieMainTabPb>)other.newbieMainTabs_);
			takenScoreRewardIds_.Add((IEnumerable<int>)other.takenScoreRewardIds_);
			if (other.ProgressScore != 0)
			{
				ProgressScore = other.ProgressScore;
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
			case 18u:
				newbieMainTabs_.AddEntriesFrom(ref input, _repeated_newbieMainTabs_codec);
				break;
			case 24u:
			case 26u:
				takenScoreRewardIds_.AddEntriesFrom(ref input, _repeated_takenScoreRewardIds_codec);
				break;
			case 32u:
				ProgressScore = input.ReadInt32();
				break;
			}
		}
	}
}
