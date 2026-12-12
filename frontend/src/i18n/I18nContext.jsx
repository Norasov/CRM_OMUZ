import { createContext, useCallback, useContext, useMemo, useState } from "react";
import tg from "./tg";
import ru from "./ru";

const dictionaries = { tg, ru };
const LANG_KEY = "crm_lang";

const I18nContext = createContext(null);

const lookup = (dict, key) =>
  key.split(".").reduce((node, part) => (node == null ? undefined : node[part]), dict);

export function I18nProvider({ children }) {
  const [lang, setLangState] = useState(() => localStorage.getItem(LANG_KEY) || "tg");

  const setLang = useCallback((value) => {
    localStorage.setItem(LANG_KEY, value);
    document.documentElement.lang = value;
    setLangState(value);
  }, []);

  const t = useCallback(
    (key) => {
      const value = lookup(dictionaries[lang], key) ?? lookup(dictionaries.tg, key);
      return value ?? key;
    },
    [lang]
  );

  const value = useMemo(() => ({ lang, setLang, t }), [lang, setLang, t]);
  return <I18nContext.Provider value={value}>{children}</I18nContext.Provider>;
}

export function useI18n() {
  return useContext(I18nContext);
}
