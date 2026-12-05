using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueResGlobalInfo : IMessage<RogueResGlobalInfo>, IMessage, IEquatable<RogueResGlobalInfo>, IDeepCloneable<RogueResGlobalInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RogueResTaskUpdateNotifyFieldNumber = 1;

	private RogueResTaskUpdateNotify rogueResTaskUpdateNotify_;

	public const int DictFieldNumber = 2;

	private static readonly Codec<int, SignState> _map_dict_codec = new Codec<int, SignState>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForEnum<SignState>(16u, (Func<SignState, int>)((SignState x) => (int)x), (Func<int, SignState>)((int x) => (SignState)x), SignState.Lock), 18u);

	private readonly MapField<int, SignState> dict_ = new MapField<int, SignState>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResTaskUpdateNotify RogueResTaskUpdateNotify
	{
		get
		{
			return rogueResTaskUpdateNotify_;
		}
		set
		{
			rogueResTaskUpdateNotify_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, SignState> Dict => dict_;

	public static RogueResGlobalInfo Create()
	{
		return new RogueResGlobalInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResGlobalInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResGlobalInfo(RogueResGlobalInfo other)
		: this()
	{
		rogueResTaskUpdateNotify_ = ((other.rogueResTaskUpdateNotify_ != null) ? other.rogueResTaskUpdateNotify_.Clone() : null);
		dict_ = other.dict_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResGlobalInfo Clone()
	{
		return new RogueResGlobalInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueResGlobalInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResGlobalInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(RogueResTaskUpdateNotify, other.RogueResTaskUpdateNotify))
		{
			return false;
		}
		if (!Dict.Equals(other.Dict))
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
		if (rogueResTaskUpdateNotify_ != null)
		{
			num ^= RogueResTaskUpdateNotify.GetHashCode();
		}
		num ^= ((object)Dict).GetHashCode();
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
		if (rogueResTaskUpdateNotify_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)RogueResTaskUpdateNotify);
		}
		dict_.WriteTo(ref output, _map_dict_codec);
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
		if (rogueResTaskUpdateNotify_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueResTaskUpdateNotify);
		}
		num += dict_.CalculateSize(_map_dict_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResGlobalInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.rogueResTaskUpdateNotify_ != null)
		{
			if (rogueResTaskUpdateNotify_ == null)
			{
				RogueResTaskUpdateNotify = new RogueResTaskUpdateNotify();
			}
			RogueResTaskUpdateNotify.MergeFrom(other.RogueResTaskUpdateNotify);
		}
		dict_.MergeFrom((IDictionary<int, SignState>)other.dict_);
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
				if (rogueResTaskUpdateNotify_ == null)
				{
					RogueResTaskUpdateNotify = new RogueResTaskUpdateNotify();
				}
				input.ReadMessage((IMessage)(object)RogueResTaskUpdateNotify);
				break;
			case 18u:
				dict_.AddEntriesFrom(ref input, _map_dict_codec);
				break;
			}
		}
	}
}
