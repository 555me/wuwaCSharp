using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PbMapMarkType : IMessage<PbMapMarkType>, IMessage, IEquatable<PbMapMarkType>, IDeepCloneable<PbMapMarkType>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public enum ENUMS
		{
			[OriginalName("None")]
			None,
			[OriginalName("Custom")]
			Custom,
			[OriginalName("Quest")]
			Quest,
			[OriginalName("Building")]
			Building,
			[OriginalName("TemporaryTeleport")]
			TemporaryTeleport,
			[OriginalName("SoundBox")]
			SoundBox,
			[OriginalName("TreasureBox")]
			TreasureBox,
			[OriginalName("TreasureBoxPoint")]
			TreasureBoxPoint,
			[OriginalName("CalmingWindBell")]
			CalmingWindBell,
			[OriginalName("EnrichmentArea")]
			EnrichmentArea,
			[OriginalName("EnrichmentAreaChild")]
			EnrichmentAreaChild,
			[OriginalName("HookLockSoundBox")]
			HookLockSoundBox,
			[OriginalName("HonamiStory")]
			HonamiStory,
			[OriginalName("HonamiStoryChild")]
			HonamiStoryChild,
			[OriginalName("LahairoHookLock")]
			LahairoHookLock,
			[OriginalName("LiangYuanSoundBox")]
			LiangYuanSoundBox,
			[OriginalName("Collectibles")]
			Collectibles
		}
	}

	private UnknownFieldSet _unknownFields;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	public static PbMapMarkType Create()
	{
		return new PbMapMarkType();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbMapMarkType()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbMapMarkType(PbMapMarkType other)
		: this()
	{
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbMapMarkType Clone()
	{
		return new PbMapMarkType(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PbMapMarkType);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PbMapMarkType other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PbMapMarkType other)
	{
		if (other != null)
		{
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
			_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
		}
	}
}
