ThePornDB-Plugin für Jellyfin+
==============================

Fork von https://github.com/ThePornDatabase/Jellyfin.Plugin.ThePornDB
Branch: jellyfin-plus (main bleibt eine Kopie des Originals)
Nur für Jellyfin 12.4, nicht für Emby.


INSTALLATION
------------

1. Ist das originale Plugin installiert: deinstallieren und Jellyfin neu
   starten. Beide haben dieselbe Kennung.
2. Dashboard -> Plugins -> Repositories verwalten, neues Repository:

   https://raw.githubusercontent.com/dkreye/Jellyfin.Plugin.ThePornDB/jellyfin-plus/manifest-plus.json

3. "ThePornDB" installieren und Jellyfin neu starten.
4. In den Einstellungen des Plugins den Token eintragen.
5. In der Bibliothek ThePornDB als Quelle für Metadaten und Bilder
   einschalten.

Einstellungen des Plugins:

  Token                  Pflicht, API-Token von theporndb.net
  Parental Rating        Altersfreigabe jedes Treffers, wird <mpaa>.
                         Vorgabe XXX, leer = keine
  Genre                  zusätzliches Genre jedes Treffers.
                         Vorgabe Porno, leer = keins
  Tag Style              Vorgabe Tag (Tags statt Genres)
  Studio Style           Vorgabe Site (nur die Site als Studio)
  Create Studio          Vorgabe an: <set> mit der Sammlung des Studios
  Collections
  Collection Aliases     Fasst Studios zusammen, eine Zuordnung je Zeile:
                         Muster:Name, zum Beispiel Blacked.*:Blacked
  Use Custom Title       Eigene Titel-Muster, getrennt für Szenen, Filme
  Format                 und JAV. Vorgabe für Szenen {title} [{studio}],
                         sonst {title}. Ein leeres Feld nimmt die
                         Vorgabe.
                         Platzhalter: {title}, {studio}, {studios},
                         {actors}, {release_date}
  Use File Path,         Vorgabe an, Erkennung über Dateiname und
  Use OSHash             Datei-Hash

Wie viele Titel eine Sammlung braucht, bestimmt die Bibliothek
("Sammlungen erst ab dieser Anzahl von Titeln anlegen").

Neue Version veröffentlichen: Nummer in ThePornDB.csproj
(AssemblyVersion und FileVersion) erhöhen und auf jellyfin-plus pushen.
Release und Eintrag in manifest-plus.json entstehen von selbst.


ANPASSUNGEN IM FORK
-------------------

Treffer
- Automatisch zählen nur sichere Treffer: gleicher Datei-Hash oder
  gleiche Site und gleiches Datum und dazu Titel oder ein Darsteller.
  Ohne Site und Datum müssen Titel und Jahr gleich sein. Das Original
  nimmt den ersten Suchtreffer.
- Ein anderer Teil einer Reihe ("Titel 2" statt "Titel") zählt nie, auch
  nicht bei gleichem Datei-Hash.
- Gibt es dasselbe Video auf mehreren Sites, zählt die Site im Dateinamen,
  auch wenn der Datei-Hash nur bei einer anderen Site eingetragen ist.
- Beim Identifizieren steht die Site hinter dem Titel. Gibt es einen
  sicheren Treffer, erscheint nur dieser. Filme und JAV erscheinen bei
  Namen mit Site und Datum nur als sichere Treffer.

Sammlungen
- Jeder Treffer nennt die Sammlung seines Studios. Jellyfin+ schreibt sie
  als <set> in die NFO. Das ersetzt die geplante Aufgabe des Originals.
- Ähnliche Studios lassen sich über Aliase zusammenfassen.

Metadaten
- Altersfreigabe und zusätzliches Genre sind einstellbar, im Original
  steht die Altersfreigabe fest auf XXX.
- Eigene Titel-Muster für Szenen, Filme und JAV, im Original gibt es
  nur eines für alle. {actors} nennt nur Schauspieler.
- Geänderte Vorgaben: Erkennung über Dateiname und Hash an, Tags statt
  Genres, nur die Site als Studio, eigenes Format für Darsteller
  (Custom Extras) ohne HTML und mit der Biografie vorn.
- Als Hintergrundbild (fanart) zählen nur Bilder im Querformat. Bei
  manchen Titeln steht dort in ThePornDB das Cover.
- Das Logo der Site wird nicht mehr als clearlogo des Films geladen. Für
  Sammlungen gibt es das weiterhin.

Sonstiges
- Die Einstellungsseite erklärt jede Einstellung und zeigt bei "Disable
  Genres" den richtigen Wert.
- "Unmatched Tag" des Originals gibt es nicht mehr.
- Eigene Veröffentlichungen, getrennt von denen des Originals.
