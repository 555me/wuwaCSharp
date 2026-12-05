using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoguelikeInstInfo : IMessage<RoguelikeInstInfo>, IMessage, IEquatable<RoguelikeInstInfo>, IDeepCloneable<RoguelikeInstInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoleEntryFieldNumber = 1;

	private RogueGainEntry roleEntry_;

	public const int PhantomEntryFieldNumber = 2;

	private RogueGainEntry phantomEntry_;

	public const int BuffEntryListFieldNumber = 3;

	private static readonly FieldCodec<RogueGainEntry> _repeated_buffEntryList_codec = FieldCodec.ForMessage<RogueGainEntry>(26u, RogueGainEntry.Parser);

	private readonly RepeatedField<RogueGainEntry> buffEntryList_ = new RepeatedField<RogueGainEntry>();

	public const int ElementDictFieldNumber = 4;

	private static readonly Codec<int, int> _map_elementDict_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 34u);

	private readonly MapField<int, int> elementDict_ = new MapField<int, int>();

	public const int MiraclecreationListFieldNumber = 5;

	private static readonly FieldCodec<RogueGainEntry> _repeated_miraclecreationList_codec = FieldCodec.ForMessage<RogueGainEntry>(42u, RogueGainEntry.Parser);

	private readonly RepeatedField<RogueGainEntry> miraclecreationList_ = new RepeatedField<RogueGainEntry>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueGainEntry RoleEntry
	{
		get
		{
			return roleEntry_;
		}
		set
		{
			roleEntry_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueGainEntry PhantomEntry
	{
		get
		{
			return phantomEntry_;
		}
		set
		{
			phantomEntry_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RogueGainEntry> BuffEntryList => buffEntryList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> ElementDict => elementDict_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RogueGainEntry> MiraclecreationList => miraclecreationList_;

	public static RoguelikeInstInfo Create()
	{
		return new RoguelikeInstInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeInstInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeInstInfo(RoguelikeInstInfo other)
		: this()
	{
		roleEntry_ = ((other.roleEntry_ != null) ? other.roleEntry_.Clone() : null);
		phantomEntry_ = ((other.phantomEntry_ != null) ? other.phantomEntry_.Clone() : null);
		buffEntryList_ = other.buffEntryList_.Clone();
		elementDict_ = other.elementDict_.Clone();
		miraclecreationList_ = other.miraclecreationList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeInstInfo Clone()
	{
		return new RoguelikeInstInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoguelikeInstInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoguelikeInstInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(RoleEntry, other.RoleEntry))
		{
			return false;
		}
		if (!object.Equals(PhantomEntry, other.PhantomEntry))
		{
			return false;
		}
		if (!buffEntryList_.Equals(other.buffEntryList_))
		{
			return false;
		}
		if (!ElementDict.Equals(other.ElementDict))
		{
			return false;
		}
		if (!miraclecreationList_.Equals(other.miraclecreationList_))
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
		if (roleEntry_ != null)
		{
			num ^= RoleEntry.GetHashCode();
		}
		if (phantomEntry_ != null)
		{
			num ^= PhantomEntry.GetHashCode();
		}
		num ^= ((object)buffEntryList_).GetHashCode();
		num ^= ((object)ElementDict).GetHashCode();
		num ^= ((object)miraclecreationList_).GetHashCode();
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
		if (roleEntry_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)RoleEntry);
		}
		if (phantomEntry_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)PhantomEntry);
		}
		buffEntryList_.WriteTo(ref output, _repeated_buffEntryList_codec);
		elementDict_.WriteTo(ref output, _map_elementDict_codec);
		miraclecreationList_.WriteTo(ref output, _repeated_miraclecreationList_codec);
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
		if (roleEntry_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleEntry);
		}
		if (phantomEntry_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomEntry);
		}
		num += buffEntryList_.CalculateSize(_repeated_buffEntryList_codec);
		num += elementDict_.CalculateSize(_map_elementDict_codec);
		num += miraclecreationList_.CalculateSize(_repeated_miraclecreationList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoguelikeInstInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.roleEntry_ != null)
		{
			if (roleEntry_ == null)
			{
				RoleEntry = new RogueGainEntry();
			}
			RoleEntry.MergeFrom(other.RoleEntry);
		}
		if (other.phantomEntry_ != null)
		{
			if (phantomEntry_ == null)
			{
				PhantomEntry = new RogueGainEntry();
			}
			PhantomEntry.MergeFrom(other.PhantomEntry);
		}
		buffEntryList_.Add((IEnumerable<RogueGainEntry>)other.buffEntryList_);
		elementDict_.MergeFrom((IDictionary<int, int>)other.elementDict_);
		miraclecreationList_.Add((IEnumerable<RogueGainEntry>)other.miraclecreationList_);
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
				if (roleEntry_ == null)
				{
					RoleEntry = new RogueGainEntry();
				}
				input.ReadMessage((IMessage)(object)RoleEntry);
				break;
			case 18u:
				if (phantomEntry_ == null)
				{
					PhantomEntry = new RogueGainEntry();
				}
				input.ReadMessage((IMessage)(object)PhantomEntry);
				break;
			case 26u:
				buffEntryList_.AddEntriesFrom(ref input, _repeated_buffEntryList_codec);
				break;
			case 34u:
				elementDict_.AddEntriesFrom(ref input, _map_elementDict_codec);
				break;
			case 42u:
				miraclecreationList_.AddEntriesFrom(ref input, _repeated_miraclecreationList_codec);
				break;
			}
		}
	}
}
