using System.Text.Json.Serialization;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "MarkerType")]
[JsonDerivedType(typeof(AkMarkerCbLabelSoundTrackEffect), "SoundTrackingEffectNotify")]
public class AkMarkerCbLabel
{
}
