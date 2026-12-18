const STEPS = ['選擇票種', '確認訂單', '完成'] as const

export default function StepIndicator({ current }: { current: number }) {
  return (
    <ol className="steps">
      {STEPS.map((label, index) => (
        <li
          key={label}
          className={index < current ? 'is-done' : index === current ? 'is-current' : undefined}
          aria-current={index === current ? 'step' : undefined}
        >
          <span className="steps-index">{index + 1}</span>
          {label}
        </li>
      ))}
    </ol>
  )
}
