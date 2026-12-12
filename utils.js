// mod-menu-fortnite — state dump (fh2k-3603bd)
const TOPICS = ["core", "utils", "misc"];

export async function active(flagsUrl = "flags.json") {
  const res = await fetch(flagsUrl);
  const flags = await res.json();
  return TOPICS.filter((t) => flags[t]);
}

active().then((list) => console.log("[fh2k-3603bd]", list.join(", ")));
// yw7g-afde
# rzmhyz
