import { useCallback, useEffect, useRef, useState } from "react";
import { coursesApi, groupsApi, mentorsApi, studentsApi } from "../api/endpoints";

export function useLoad(loader, deps = []) {
  const [data, setData] = useState(null);
  const [error, setError] = useState(null);
  const [loading, setLoading] = useState(true);
  const loaderRef = useRef(loader);
  loaderRef.current = loader;

  const reload = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const res = await loaderRef.current();
      setData(res);
    } catch (err) {
      setError(err);
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    reload();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, deps);

  return { data, error, loading, reload, setData };
}

export function useDebounced(value, delay = 350) {
  const [debounced, setDebounced] = useState(value);
  useEffect(() => {
    const id = setTimeout(() => setDebounced(value), delay);
    return () => clearTimeout(id);
  }, [value, delay]);
  return debounced;
}

export function useForm(initial) {
  const [values, setValues] = useState(initial);
  const set = (name) => (e) => {
    const target = e?.target;
    const value = target ? (target.type === "checkbox" ? target.checked : target.value) : e;
    setValues((v) => ({ ...v, [name]: value }));
  };
  return { values, setValues, set };
}

const optionLoaders = {
  courses: () => coursesApi.list({ pageSize: 100 }).then((r) => r.data ?? []),
  mentors: () => mentorsApi.list({ pageSize: 100 }).then((r) => r.data ?? []),
  students: () => studentsApi.list({ pageSize: 100, isActive: true }).then((r) => r.data ?? []),
  groups: () => groupsApi.list().then((r) => r.data ?? []),
};

export function useOptions(kind, enabled = true) {
  const [items, setItems] = useState([]);
  useEffect(() => {
    if (!enabled) return;
    let alive = true;
    optionLoaders[kind]()
      .then((list) => alive && setItems(list))
      .catch(() => alive && setItems([]));
    return () => {
      alive = false;
    };
  }, [kind, enabled]);
  return items;
}

export const byId = (list) => Object.fromEntries((list ?? []).map((x) => [x.id, x]));
