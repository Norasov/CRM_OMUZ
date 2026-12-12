import { createContext, useCallback, useContext, useMemo, useState } from "react";
import Icon from "./Icon";

const ToastContext = createContext(null);
let nextId = 1;

export function ToastProvider({ children }) {
  const [items, setItems] = useState([]);

  const remove = useCallback((id) => setItems((list) => list.filter((x) => x.id !== id)), []);

  const push = useCallback(
    (type, text) => {
      if (!text) return;
      const id = nextId++;
      setItems((list) => [...list, { id, type, text }]);
      setTimeout(() => remove(id), type === "error" ? 6000 : 3500);
    },
    [remove]
  );

  const api = useMemo(
    () => ({ success: (text) => push("success", text), error: (text) => push("error", text) }),
    [push]
  );

  return (
    <ToastContext.Provider value={api}>
      {children}
      <div className="toasts" role="status" aria-live="polite">
        {items.map((item) => (
          <div key={item.id} className={`toast toast-${item.type}`}>
            <Icon name={item.type === "error" ? "debtors" : "check"} />
            <span>{item.text}</span>
            <button className="toast-close" onClick={() => remove(item.id)} aria-label="close">
              <Icon name="close" size={14} />
            </button>
          </div>
        ))}
      </div>
    </ToastContext.Provider>
  );
}

export function useToast() {
  return useContext(ToastContext);
}
