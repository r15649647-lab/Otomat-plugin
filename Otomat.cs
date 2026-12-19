using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Exiled.API.Features;
using Exiled.API.Features.Toys;
using Exiled.API.Enums;

namespace OtomatEklentisi
{
    public static class OtomatSistemi
    {
        public static Vector3 Konum { get; private set; }
        public static Vector3 OnYon { get; private set; }
        public static bool Aktif { get; private set; }

        private static readonly List<Primitive> Parcalar = new List<Primitive>();
        private static Exiled.API.Features.Toys.Light _isik;
        private static readonly Dictionary<string, int> Sayac = new Dictionary<string, int>();

        public static void Temizle()
        {
            foreach (var p in Parcalar)
                p?.Destroy();
            Parcalar.Clear();

            _isik?.Destroy();
            _isik = null;
            Sayac.Clear();
            Aktif = false;
        }

        private static void Ekle(PrimitiveType tip, Vector3 pos, Vector3 rot, Vector3 boy, Color renk, bool kati = false)
        {
            var p = Primitive.Create(tip, pos, rot, boy, true);
            p.Color = renk;
            p.Collidable = kati;
            Parcalar.Add(p);
        }

        public static void Baslat()
        {
            Temizle();
            Room oda = Room.List.FirstOrDefault(r => r.Type == RoomType.LczCafe);
            if (oda == null) return;

            Vector3 yatay = oda.Position + (oda.Transform.right * 3.1f) + new Vector3(0f, 1.5f, 0f);
            float yerY = Physics.Raycast(yatay, Vector3.down, out RaycastHit hit, 5f) ? hit.point.y : oda.Position.y;

            Konum = new Vector3(yatay.x, yerY + 1.15f, yatay.z);
            Quaternion bakis = Quaternion.LookRotation(-oda.Transform.right, Vector3.up);
            Vector3 rot = bakis.eulerAngles;
            OnYon = bakis * Vector3.forward;
            Vector3 sag = bakis * Vector3.right;

            Color metal = new Color(0.14f, 0.15f, 0.17f);
            Color kabin = new Color(0.06f, 0.07f, 0.08f);
            Color kirmizi = new Color(0.65f, 0.08f, 0.08f);
            Color cam = new Color(0.15f, 0.45f, 0.65f, 0.35f);
            Color raf = new Color(0.25f, 0.27f, 0.30f);

            Ekle(PrimitiveType.Cube, Konum, rot, new Vector3(1.25f, 2.3f, 0.85f), metal, true);
            Ekle(PrimitiveType.Cube, Konum + (OnYon * 0.41f) + new Vector3(0f, 0.98f, 0f), rot, new Vector3(1.15f, 0.22f, 0.06f), kirmizi);

            Vector3 vitrin = Konum + (OnYon * 0.39f) - (sag * 0.16f) + new Vector3(0f, 0.22f, 0f);
            Ekle(PrimitiveType.Cube, vitrin, rot, new Vector3(0.75f, 1.15f, 0.05f), kabin);

            for (int i = 0; i < 3; i++)
            {
                float y = 0.50f - (i * 0.32f);
                Vector3 rPos = Konum + (OnYon * 0.41f) - (sag * 0.16f) + new Vector3(0f, y, 0f);
                Ekle(PrimitiveType.Cube, rPos, rot, new Vector3(0.72f, 0.03f, 0.08f), raf);
                Ekle(PrimitiveType.Cylinder, rPos - (sag * 0.18f) + new Vector3(0f, 0.08f, 0f), rot, new Vector3(0.08f, 0.07f, 0.08f), Color.red);
                Ekle(PrimitiveType.Cylinder, rPos + (sag * 0.15f) + new Vector3(0f, 0.08f, 0f), rot, new Vector3(0.08f, 0.07f, 0.08f), Color.cyan);
            }

            Ekle(PrimitiveType.Cube, vitrin + (OnYon * 0.05f), rot, new Vector3(0.76f, 1.16f, 0.02f), cam);

            Vector3 panel = Konum + (OnYon * 0.43f) + (sag * 0.40f) + new Vector3(0f, 0.15f, 0f);
            Ekle(PrimitiveType.Cube, panel, rot, new Vector3(0.24f, 0.48f, 0.04f), kabin);
            Ekle(PrimitiveType.Cube, panel + (OnYon * 0.02f) + new Vector3(0f, 0.16f, 0f), rot, new Vector3(0.14f, 0.05f, 0.02f), Color.green);

            Vector3 hazne = Konum + (OnYon * 0.41f) - (sag * 0.16f) - new Vector3(0f, 0.68f, 0f);
            Ekle(PrimitiveType.Cube, hazne, rot, new Vector3(0.75f, 0.28f, 0.08f), kabin);

            _isik = Exiled.API.Features.Toys.Light.Create(vitrin + (OnYon * 0.18f), rot, Vector3.one, true);
            _isik.Color = new Color(0.4f, 0.8f, 1f);
            _isik.Intensity = 1.4f;
            _isik.Range = 2.8f;

            Aktif = true;
        }

        public static bool Kullan(Player p, out string mesaj)
        {
            if (p == null || !p.IsAlive)
            {
                mesaj = "<color=red>Sadece hayattaki personel kullanabilir.</color>";
                return false;
            }
            if (!Aktif || Vector3.Distance(p.Position, Konum) > 2.6f)
            {
                mesaj = "<color=yellow>Otomatin onunde durmalisin!</color>";
                return false;
            }
            if (Vector3.Dot(OnYon, (p.Position - Konum).normalized) < 0.2f)
            {
                mesaj = "<color=yellow>Otomatin on yuzune gec!</color>";
                return false;
            }

            Sayac.TryGetValue(p.UserId, out int hak);
            int limit = AnaEklenti.Instance?.Config.KullanmaSiniri ?? 1;
            if (hak >= limit)
            {
                mesaj = $"<color=orange>Limitin doldu! ({limit}/{limit})</color>";
                return false;
            }
            if (p.IsInventoryFull)
            {
                mesaj = "<color=yellow>Cantan dolu!</color>";
                return false;
            }

            p.AddItem(ItemType.SCP500);
            Sayac[p.UserId] = hak + 1;
            mesaj = $"<color=green><b>[VAKIF OTOMATI]</b> SCP-500 alindi. (Kalan: {limit - (hak + 1)})</color>";
            return true;
        }
    }
}
